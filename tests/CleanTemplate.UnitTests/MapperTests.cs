using CleanTemplate.Api.Projects;
using CleanTemplate.Application.Common;
using CleanTemplate.Application.Projects;
using CleanTemplate.Application.Projects.Commands;

namespace CleanTemplate.UnitTests;

public class MapperTests
{
    private static readonly Guid Id = Guid.NewGuid();

    [Test]
    public void Create_request_becomes_a_command() =>
        new CreateProjectMapper().ToEntity(new CreateProjectRequest("Website")).Should().Be(new CreateProjectCommand("Website"));

    [Test]
    public void Add_work_item_request_becomes_a_command() =>
        new AddWorkItemMapper().ToEntity(new AddWorkItemRequest(Id, "Home page")).Should().Be(new AddWorkItemCommand(Id, "Home page"));

    [Test]
    public void Project_becomes_a_response_with_every_field()
    {
        var project = new ProjectDetails(Id, "Website", true, DateTime.UnixEpoch, [new WorkItemDto(Id, "Home page", "Done")]);

        new GetProjectMapper().FromEntity(project).Should().BeEquivalentTo(project);
    }

    [Test]
    public void Page_becomes_a_response_with_every_field()
    {
        var page = new PagedResult<ProjectSummary>([new ProjectSummary(Id, "Website", true, 5, 3)], 2, 10, 11);

        new ListProjectsMapper().FromEntity(page).Should().BeEquivalentTo(page);
    }
}
