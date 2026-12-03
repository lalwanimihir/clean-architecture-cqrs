using MediatR;

namespace CleanTemplate.Application.Projects.Commands;

public record StartWorkItemCommand(Guid ProjectId, Guid WorkItemId) : IRequest;

public class StartWorkItemHandler(IProjectRepository projects) : IRequestHandler<StartWorkItemCommand>
{
    public async Task Handle(StartWorkItemCommand command, CancellationToken cancellationToken)
    {
        var project = await projects.GetRequiredAsync(command.ProjectId, cancellationToken);
        project.EnsureHasItem(command.WorkItemId);
        project.StartWorkItem(command.WorkItemId);
        await projects.SaveAsync(cancellationToken);
    }
}
