using CleanTemplate.Application.Common;
using FluentValidation;
using MediatR;

namespace CleanTemplate.Application.Projects.Queries;

public record ListProjectsQuery(int Page, int PageSize, bool IncludeArchived) : IRequest<PagedResult<ProjectSummary>>;

public class ListProjectsValidator : AbstractValidator<ListProjectsQuery>
{
    public ListProjectsValidator()
    {
        RuleFor(q => q.Page).InclusiveBetween(1, 100_000);
        RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
    }
}

public class ListProjectsHandler(IProjectQueries queries)
    : IRequestHandler<ListProjectsQuery, PagedResult<ProjectSummary>>
{
    public Task<PagedResult<ProjectSummary>> Handle(ListProjectsQuery query, CancellationToken cancellationToken) =>
        queries.ListAsync(query.Page, query.PageSize, query.IncludeArchived, cancellationToken);
}
