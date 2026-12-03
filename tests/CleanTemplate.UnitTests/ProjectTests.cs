using CleanTemplate.Domain;
using CleanTemplate.Domain.Projects;

namespace CleanTemplate.UnitTests;

public class ProjectTests
{
    private static readonly DateTime Now = new(2030, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private static Project NewProject() => Project.Create("Website", Now);

    [Test]
    public void New_project_is_active_and_has_a_trimmed_name()
    {
        var project = Project.Create("  Website  ", Now);

        project.Name.Should().Be("Website");
        project.IsArchived.Should().BeFalse();
        project.CreatedAt.Should().Be(Now);
    }

    [TestCase("")]
    [TestCase("   ")]
    [TestCase(null)]
    public void Project_needs_a_name(string? name)
    {
        var act = () => Project.Create(name!, Now);
        act.Should().Throw<DomainException>();
    }

    [Test]
    public void Project_name_has_a_maximum_length()
    {
        var longest = new string('a', Project.MaxNameLength);

        Project.Create(longest, Now).Name.Should().Be(longest);
        var act = () => Project.Create(longest + "a", Now);
        act.Should().Throw<DomainException>();
    }

    [Test]
    public void Work_item_goes_from_todo_to_done()
    {
        var project = NewProject();
        var item = project.AddWorkItem("Home page");
        item.Status.Should().Be(WorkItemStatus.Todo);

        project.StartWorkItem(item.Id);
        item.Status.Should().Be(WorkItemStatus.InProgress);

        project.CompleteWorkItem(item.Id);
        item.Status.Should().Be(WorkItemStatus.Done);
    }

    [Test]
    public void Work_item_cannot_skip_or_repeat_a_step()
    {
        var project = NewProject();
        var item = project.AddWorkItem("Home page");

        project.Invoking(p => p.CompleteWorkItem(item.Id)).Should().Throw<DomainException>();
        project.StartWorkItem(item.Id);
        project.Invoking(p => p.StartWorkItem(item.Id)).Should().Throw<DomainException>();
        project.CompleteWorkItem(item.Id);
        project.Invoking(p => p.StartWorkItem(item.Id)).Should().Throw<DomainException>();
    }

    [Test]
    public void Work_item_of_another_project_is_refused()
    {
        var item = NewProject().AddWorkItem("Home page");

        NewProject().Invoking(p => p.StartWorkItem(item.Id)).Should().Throw<DomainException>();
    }

    [Test]
    public void Project_with_unfinished_work_cannot_be_archived()
    {
        var project = NewProject();
        project.AddWorkItem("Home page");

        project.Invoking(p => p.Archive()).Should().Throw<DomainException>();
        project.IsArchived.Should().BeFalse();
    }

    [Test]
    public void Archived_project_cannot_be_changed()
    {
        var project = NewProject();
        project.Archive();

        project.Invoking(p => p.AddWorkItem("Late idea")).Should().Throw<DomainException>();
        project.Invoking(p => p.Archive()).Should().Throw<DomainException>();
    }

    [Test]
    public void Every_change_gives_a_new_version()
    {
        var project = NewProject();
        var before = project.Version;
        project.AddWorkItem("Home page");

        project.Version.Should().NotBe(before);
    }
}
