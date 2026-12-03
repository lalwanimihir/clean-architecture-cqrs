using CleanTemplate.Application.Behaviors;
using CleanTemplate.Application.Projects.Commands;
using CleanTemplate.Application.Projects.Queries;
using FluentValidation;

namespace CleanTemplate.UnitTests;

public class ValidationTests
{
    [TestCase("Website", true)]
    [TestCase("", false)]
    [TestCase("   ", false)]
    [TestCase(null, false)]
    public void Project_name_is_checked(string? name, bool valid) =>
        new CreateProjectValidator().Validate(new CreateProjectCommand(name!)).IsValid.Should().Be(valid);

    [TestCase(1, 1, true)]
    [TestCase(1, 100, true)]
    [TestCase(0, 20, false)]
    [TestCase(1, 0, false)]
    [TestCase(1, 101, false)]
    public void Paging_is_checked(int page, int pageSize, bool valid) =>
        new ListProjectsValidator().Validate(new ListProjectsQuery(page, pageSize, false)).IsValid.Should().Be(valid);

    [Test]
    public async Task Bad_request_never_reaches_the_handler()
    {
        var handlerCalls = 0;
        var act = () => Run(new CreateProjectCommand(""), () => handlerCalls++);

        (await act.Should().ThrowAsync<ValidationException>()).Which.Errors.Should().ContainSingle(e => e.PropertyName == "Name");
        handlerCalls.Should().Be(0);
    }

    [Test]
    public async Task Good_request_reaches_the_handler_once()
    {
        var handlerCalls = 0;
        await Run(new CreateProjectCommand("Website"), () => handlerCalls++);

        handlerCalls.Should().Be(1);
    }

    private static Task<Guid> Run(CreateProjectCommand command, Action onHandler)
    {
        var behavior = new ValidationBehavior<CreateProjectCommand, Guid>([new CreateProjectValidator()]);
        return behavior.Handle(command, _ =>
        {
            onHandler();
            return Task.FromResult(Guid.NewGuid());
        }, default);
    }
}
