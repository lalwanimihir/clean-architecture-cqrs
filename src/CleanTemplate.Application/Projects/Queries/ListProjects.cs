using CleanTemplate.Application.Common;
using MediatR;

namespace CleanTemplate.Application.Projects.Queries;

public record ListProjectsQuery(int Page, int PageSize, bool IncludeArchived) : IRequest<PagedResult<ProjectSummary>>;

public class ListProjectsHandler(IProjectQueries queries)
    : IRequestHandler<ListProjectsQuery, PagedResult<ProjectSummary>>
{
    public Task<PagedResult<ProjectSummary>> Handle(ListProjectsQuery query, CancellationToken cancellationToken) =>
        queries.ListAsync(query.Page, query.PageSize, query.IncludeArchived, cancellationToken);
}
