using CleanTemplate.Application.Common;
using CleanTemplate.Application.Projects;
using CleanTemplate.Application.Projects.Commands;
using CleanTemplate.Domain.Projects;

namespace CleanTemplate.UnitTests;

public class CreateProjectHandlerTests
{
    private readonly FakeRepository _projects = new();

    private CreateProjectHandler Handler => new(_projects, TimeProvider.System);

    [SetUp]
    public void SetUp() => _projects.Clear();

    [Test]
    public async Task Saves_the_new_project()
    {
        var id = await Handler.Handle(new CreateProjectCommand("Website"), default);

        _projects.Saved.Should().ContainSingle(p => p.Id == id && p.Name == "Website");
    }

    [Test]
    public async Task Refuses_a_name_that_is_taken_even_with_extra_spaces()
    {
        await Handler.Handle(new CreateProjectCommand("Website"), default);
        var act = () => Handler.Handle(new CreateProjectCommand(" Website "), default);

        await act.Should().ThrowAsync<ConflictException>();
        _projects.Saved.Should().HaveCount(1);
    }

    private sealed class FakeRepository : IProjectRepository
    {
        private readonly List<Project> _added = [];

        public List<Project> Saved { get; } = [];

        public void Clear()
        {
            _added.Clear();
            Saved.Clear();
        }

        public Task<Project?> GetAsync(Guid id, CancellationToken ct) => Task.FromResult(Saved.Find(p => p.Id == id));

        public Task<bool> NameExistsAsync(string name, CancellationToken ct) => Task.FromResult(Saved.Any(p => p.Name == name));

        public void Add(Project project) => _added.Add(project);

        public Task SaveAsync(CancellationToken ct)
        {
            Saved.AddRange(_added);
            _added.Clear();
            return Task.CompletedTask;
        }
    }
}
