using CleanTemplate.Domain.Projects;
using FluentValidation;
using MediatR;

namespace CleanTemplate.Application.Projects.Commands;

public record AddWorkItemCommand(Guid ProjectId, string Title) : IRequest<Guid>;

public class AddWorkItemValidator : AbstractValidator<AddWorkItemCommand>
{
    public AddWorkItemValidator() => RuleFor(c => c.Title).NotEmpty().MaximumLength(WorkItem.MaxTitleLength);
}

public class AddWorkItemHandler(IProjectRepository projects) : IRequestHandler<AddWorkItemCommand, Guid>
{
    public async Task<Guid> Handle(AddWorkItemCommand command, CancellationToken cancellationToken)
    {
        var project = await projects.GetRequiredAsync(command.ProjectId, cancellationToken);
        var item = project.AddWorkItem(command.Title);
        await projects.SaveAsync(cancellationToken);
        return item.Id;
    }
}
