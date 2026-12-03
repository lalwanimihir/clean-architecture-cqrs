using System.Net;
using System.Net.Http.Json;
using System.Text;
using CleanTemplate.Application.Common;
using CleanTemplate.Application.Projects;
using Microsoft.Extensions.DependencyInjection;

namespace CleanTemplate.IntegrationTests;

public class ProjectsApiTests
{
    private ApiFactory _factory = null!;
    private HttpClient _client = null!;

    private record Created(Guid Id);

    private record ValidationBody(Dictionary<string, string[]> Errors);

    [SetUp]
    public void SetUp()
    {
        _factory = new ApiFactory();
        _client = _factory.CreateClient();
    }

    [TearDown]
    public void TearDown()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    private async Task<Guid> Create(string name = "Website") =>
        await Id(await _client.PostAsJsonAsync("/api/projects", new { name }));

    private async Task<Guid> AddItem(Guid projectId, string title = "Home page") =>
        await Id(await _client.PostAsJsonAsync($"/api/projects/{projectId}/work-items", new { title }));

    private static async Task<Guid> Id(HttpResponseMessage response)
    {
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        return (await response.Content.ReadFromJsonAsync<Created>())!.Id;
    }

    private Task<HttpResponseMessage> Post(string path) => _client.PostAsync($"/api/projects/{path}", null);

    private async Task<ProjectDetails> Get(Guid id) =>
        (await _client.GetFromJsonAsync<ProjectDetails>($"/api/projects/{id}"))!;

    [Test]
    public async Task Created_project_can_be_read_from_its_location()
    {
        var response = await _client.PostAsJsonAsync("/api/projects", new { name = "Website" });
        var project = await _client.GetFromJsonAsync<ProjectDetails>(response.Headers.Location);

        project!.Name.Should().Be("Website");
        project.WorkItems.Should().BeEmpty();
    }

    [Test]
    public async Task Whole_life_of_a_project()
    {
        var id = await Create();
        var item = await AddItem(id);

        (await Post($"{id}/archive")).StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await Post($"{id}/work-items/{item}/complete")).StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await Post($"{id}/work-items/{item}/start")).StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await Post($"{id}/work-items/{item}/complete")).StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await Post($"{id}/archive")).StatusCode.Should().Be(HttpStatusCode.NoContent);

        var project = await Get(id);
        project.IsArchived.Should().BeTrue();
        project.WorkItems.Should().ContainSingle(i => i.Id == item && i.Status == "Done");
    }

    [Test]
    public async Task Bad_name_returns_400_with_the_field()
    {
        var response = await _client.PostAsJsonAsync("/api/projects", new { name = "" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
        (await response.Content.ReadFromJsonAsync<ValidationBody>())!.Errors.Should().ContainKey("name");
    }

    [TestCase("{}")]
    [TestCase("not json")]
    public async Task Unreadable_body_returns_400(string body)
    {
        var response = await _client.PostAsync("/api/projects", new StringContent(body, Encoding.UTF8, "application/json"));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task Same_name_returns_409_in_any_letter_case()
    {
        await Create("Website");
        var response = await _client.PostAsJsonAsync("/api/projects", new { name = "WEBSITE" });

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Test]
    public async Task Same_name_sent_in_parallel_is_created_once()
    {
        var responses = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ =>
            _client.PostAsJsonAsync("/api/projects", new { name = "Website" })));

        responses.Count(r => r.StatusCode == HttpStatusCode.Created).Should().Be(1);
        responses.Count(r => r.StatusCode == HttpStatusCode.Conflict).Should().Be(5);
    }

    [Test]
    public async Task Two_editors_cannot_overwrite_each_other()
    {
        var id = await Create();
        using var first = _factory.Services.CreateScope();
        using var second = _factory.Services.CreateScope();
        var repository1 = first.ServiceProvider.GetRequiredService<IProjectRepository>();
        var repository2 = second.ServiceProvider.GetRequiredService<IProjectRepository>();
        var copy1 = (await repository1.GetAsync(id, default))!;
        var copy2 = (await repository2.GetAsync(id, default))!;

        copy1.AddWorkItem("Late idea");
        await repository1.SaveAsync(default);
        copy2.Archive();
        var act = () => repository2.SaveAsync(default);

        await act.Should().ThrowAsync<ConflictException>();
        (await Get(id)).IsArchived.Should().BeFalse();
    }

    [Test]
    public async Task Unknown_project_returns_404()
    {
        var id = Guid.NewGuid();

        (await _client.GetAsync($"/api/projects/{id}")).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await Post($"{id}/archive")).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task Work_item_of_another_project_returns_404()
    {
        var item = await AddItem(await Create("First"));
        var other = await Create("Second");

        (await Post($"{other}/work-items/{item}/start")).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task List_has_pages_counts_and_hides_archived_projects()
    {
        var a = await Create("A");
        await AddItem(a);
        await Create("B");
        var c = await Create("C");
        await Post($"{c}/archive");

        var page = (await _client.GetFromJsonAsync<PagedResult<ProjectSummary>>("/api/projects?page=1&pageSize=1"))!;
        page.TotalCount.Should().Be(2);
        page.Items.Should().Equal(new ProjectSummary(a, "A", false, 1, 0));

        var all = (await _client.GetFromJsonAsync<PagedResult<ProjectSummary>>("/api/projects?includeArchived=true"))!;
        all.Items.Select(p => p.Name).Should().Equal("A", "B", "C");
    }

    [Test]
    public async Task Project_id_comes_from_the_url_and_not_the_body()
    {
        var first = await Create("First");
        var second = await Create("Second");
        await _client.PostAsJsonAsync($"/api/projects/{first}/work-items", new { id = second, title = "Home page" });

        (await Get(first)).WorkItems.Should().HaveCount(1);
        (await Get(second)).WorkItems.Should().BeEmpty();
    }

    [Test]
    public async Task Empty_title_returns_400_and_adds_nothing()
    {
        var id = await Create();
        var response = await _client.PostAsJsonAsync($"/api/projects/{id}/work-items", new { title = "" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await Get(id)).WorkItems.Should().BeEmpty();
    }

    [Test]
    public async Task Bad_paging_returns_400() =>
        (await _client.GetAsync("/api/projects?pageSize=1000")).StatusCode.Should().Be(HttpStatusCode.BadRequest);

    [Test]
    public async Task OpenApi_document_lists_the_endpoints() =>
        (await _client.GetStringAsync("/openapi/v1.json")).Should().Contain("/api/projects/{id}/archive");
}
