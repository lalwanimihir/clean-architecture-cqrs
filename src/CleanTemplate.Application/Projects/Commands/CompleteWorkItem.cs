using MediatR;

namespace CleanTemplate.Application.Projects.Commands;

public record CompleteWorkItemCommand(Guid ProjectId, Guid WorkItemId) : IRequest;

public class CompleteWorkItemHandler(IProjectRepository projects) : IRequestHandler<CompleteWorkItemCommand>
{
    public async Task Handle(CompleteWorkItemCommand command, CancellationToken cancellationToken)
    {
        var project = await projects.GetRequiredAsync(command.ProjectId, cancellationToken);
        project.EnsureHasItem(command.WorkItemId);
        project.CompleteWorkItem(command.WorkItemId);
        await projects.SaveAsync(cancellationToken);
    }
}
