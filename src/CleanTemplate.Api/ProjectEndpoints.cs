using CleanTemplate.Application.Projects.Commands;
using CleanTemplate.Application.Projects.Queries;
using MediatR;

namespace CleanTemplate.Api;

/// <summary>Turns HTTP into commands and queries. There are no business rules here.</summary>
public static class ProjectEndpoints
{
    public record AddWorkItemRequest(string Title);

    public static void MapProjectEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/projects").WithTags("Projects");

        group.MapGet("/", async (ISender sender, CancellationToken ct, int page = 1, int pageSize = 20, bool includeArchived = false) =>
                TypedResults.Ok(await sender.Send(new ListProjectsQuery(page, pageSize, includeArchived), ct)))
            .ProducesValidationProblem();

        group.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
                TypedResults.Ok(await sender.Send(new GetProjectQuery(id), ct)))
            .WithName("GetProject")
            .ProducesProblem(404);

        group.MapPost("/", async (CreateProjectCommand command, ISender sender, CancellationToken ct) =>
            {
                var id = await sender.Send(command, ct);
                return TypedResults.CreatedAtRoute(new { id }, "GetProject", new { id });
            })
            .ProducesValidationProblem()
            .ProducesProblem(409);

        group.MapPost("/{id:guid}/work-items", async (Guid id, AddWorkItemRequest request, ISender sender, CancellationToken ct) =>
            {
                var workItemId = await sender.Send(new AddWorkItemCommand(id, request.Title), ct);
                return TypedResults.CreatedAtRoute(new { id = workItemId }, "GetProject", new { id });
            })
            .ProducesValidationProblem()
            .ProducesProblem(404)
            .ProducesProblem(409);

        group.MapPost("/{id:guid}/work-items/{workItemId:guid}/start", async (Guid id, Guid workItemId, ISender sender, CancellationToken ct) =>
            {
                await sender.Send(new StartWorkItemCommand(id, workItemId), ct);
                return TypedResults.NoContent();
            })
            .ProducesProblem(404)
            .ProducesProblem(409);

        group.MapPost("/{id:guid}/work-items/{workItemId:guid}/complete", async (Guid id, Guid workItemId, ISender sender, CancellationToken ct) =>
            {
                await sender.Send(new CompleteWorkItemCommand(id, workItemId), ct);
                return TypedResults.NoContent();
            })
            .ProducesProblem(404)
            .ProducesProblem(409);

        group.MapPost("/{id:guid}/archive", async (Guid id, ISender sender, CancellationToken ct) =>
            {
                await sender.Send(new ArchiveProjectCommand(id), ct);
                return TypedResults.NoContent();
            })
            .ProducesProblem(404)
            .ProducesProblem(409);
    }
}
