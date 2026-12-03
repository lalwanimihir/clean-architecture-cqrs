using MediatR;

namespace CleanTemplate.Application.Projects.Commands;

public record ArchiveProjectCommand(Guid ProjectId) : IRequest;

public class ArchiveProjectHandler(IProjectRepository projects) : IRequestHandler<ArchiveProjectCommand>
{
    public async Task Handle(ArchiveProjectCommand command, CancellationToken cancellationToken)
    {
        var project = await projects.GetRequiredAsync(command.ProjectId, cancellationToken);
        project.Archive();
        await projects.SaveAsync(cancellationToken);
    }
}
