using CleanTemplate.Application.Projects.Commands;
using FastEndpoints;
using MediatR;

namespace CleanTemplate.Api.Projects;

public class ArchiveProjectEndpoint(ISender sender) : EndpointWithoutRequest
{
    public override void Configure()
    {
        Post("{id:guid}/archive");
        Group<ProjectsGroup>();
        Description(d => d.Produces(204).ProducesProblem(404).ProducesProblem(409));
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        await sender.Send(new ArchiveProjectCommand(Route<Guid>("id")), ct);
        await Send.NoContentAsync(ct);
    }
}
