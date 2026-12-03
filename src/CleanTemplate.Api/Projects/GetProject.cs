using CleanTemplate.Application.Projects;
using CleanTemplate.Application.Projects.Queries;
using FastEndpoints;
using MediatR;

namespace CleanTemplate.Api.Projects;

public record WorkItemResponse(Guid Id, string Title, string Status);

public record ProjectResponse(
    Guid Id, string Name, bool IsArchived, DateTime CreatedAt, IReadOnlyList<WorkItemResponse> WorkItems);

public class GetProjectMapper : ResponseMapper<ProjectResponse, ProjectDetails>
{
    public override ProjectResponse FromEntity(ProjectDetails e) => new(e.Id, e.Name, e.IsArchived, e.CreatedAt,
        e.WorkItems.Select(i => new WorkItemResponse(i.Id, i.Title, i.Status)).ToList());
}

public class GetProjectEndpoint(ISender sender) : EndpointWithoutRequest<ProjectResponse, GetProjectMapper>
{
    public override void Configure()
    {
        Get("{id:guid}");
        Group<ProjectsGroup>();
        Description(d => d.ProducesProblem(404));
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var project = await sender.Send(new GetProjectQuery(Route<Guid>("id")), ct);
        await Send.OkAsync(Map.FromEntity(project), ct);
    }
}
