using CleanTemplate.Application.Projects.Commands;
using FastEndpoints;
using MediatR;

namespace CleanTemplate.Api.Projects;

public class CompleteWorkItemEndpoint(ISender sender) : EndpointWithoutRequest
{
    public override void Configure()
    {
        Post("{id:guid}/work-items/{workItemId:guid}/complete");
        Group<ProjectsGroup>();
        Description(d => d.Produces(204).ProducesProblem(404).ProducesProblem(409));
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        await sender.Send(new CompleteWorkItemCommand(Route<Guid>("id"), Route<Guid>("workItemId")), ct);
        await Send.NoContentAsync(ct);
    }
}
