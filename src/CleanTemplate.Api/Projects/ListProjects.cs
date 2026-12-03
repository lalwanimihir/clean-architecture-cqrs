using CleanTemplate.Application.Common;
using CleanTemplate.Application.Projects;
using CleanTemplate.Application.Projects.Queries;
using FastEndpoints;
using FluentValidation;
using MediatR;

namespace CleanTemplate.Api.Projects;

public class ListProjectsRequest
{
    [QueryParam]
    public int Page { get; set; } = 1;

    [QueryParam]
    public int PageSize { get; set; } = 20;

    [QueryParam]
    public bool IncludeArchived { get; set; }
}

public record ProjectListItem(Guid Id, string Name, bool IsArchived, int TotalItems, int DoneItems);

public record ListProjectsResponse(IReadOnlyList<ProjectListItem> Items, int Page, int PageSize, int TotalCount);

public class ListProjectsValidator : Validator<ListProjectsRequest>
{
    public ListProjectsValidator()
    {
        RuleFor(r => r.Page).InclusiveBetween(1, 100_000);
        RuleFor(r => r.PageSize).InclusiveBetween(1, 100);
    }
}

public class ListProjectsMapper : ResponseMapper<ListProjectsResponse, PagedResult<ProjectSummary>>
{
    public override ListProjectsResponse FromEntity(PagedResult<ProjectSummary> e) => new(
        e.Items.Select(p => new ProjectListItem(p.Id, p.Name, p.IsArchived, p.TotalItems, p.DoneItems)).ToList(),
        e.Page, e.PageSize, e.TotalCount);
}

public class ListProjectsEndpoint(ISender sender) : Endpoint<ListProjectsRequest, ListProjectsResponse, ListProjectsMapper>
{
    public override void Configure()
    {
        Get("");
        Group<ProjectsGroup>();
    }

    public override async Task HandleAsync(ListProjectsRequest req, CancellationToken ct)
    {
        var page = await sender.Send(new ListProjectsQuery(req.Page, req.PageSize, req.IncludeArchived), ct);
        await Send.OkAsync(Map.FromEntity(page), ct);
    }
}
