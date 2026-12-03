using CleanTemplate.Application.Common;
using MediatR;

namespace CleanTemplate.Application.Projects.Queries;

public record GetProjectQuery(Guid Id) : IRequest<ProjectDetails>;

public class GetProjectHandler(IProjectQueries queries) : IRequestHandler<GetProjectQuery, ProjectDetails>
{
    public async Task<ProjectDetails> Handle(GetProjectQuery query, CancellationToken cancellationToken) =>
        await queries.GetAsync(query.Id, cancellationToken) ?? throw new NotFoundException("Project", query.Id);
}
