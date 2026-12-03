using CleanTemplate.Api.Projects;
using CleanTemplate.Domain.Projects;

namespace CleanTemplate.UnitTests;

public class ValidationTests
{
    [TestCase("Website", true)]
    [TestCase("", false)]
    [TestCase("   ", false)]
    [TestCase(null, false)]
    public void Project_name_is_checked(string? name, bool valid) =>
        new CreateProjectValidator().Validate(new CreateProjectRequest(name!)).IsValid.Should().Be(valid);

    [TestCase(0, false)]
    [TestCase(WorkItem.MaxTitleLength, true)]
    [TestCase(WorkItem.MaxTitleLength + 1, false)]
    public void Work_item_title_length_is_checked(int length, bool valid) =>
        new AddWorkItemValidator().Validate(new AddWorkItemRequest(Guid.NewGuid(), new string('a', length)))
            .IsValid.Should().Be(valid);

    [TestCase(1, 1, true)]
    [TestCase(1, 100, true)]
    [TestCase(0, 20, false)]
    [TestCase(1, 0, false)]
    [TestCase(1, 101, false)]
    public void Paging_is_checked(int page, int pageSize, bool valid) =>
        new ListProjectsValidator().Validate(new ListProjectsRequest { Page = page, PageSize = pageSize })
            .IsValid.Should().Be(valid);
}
