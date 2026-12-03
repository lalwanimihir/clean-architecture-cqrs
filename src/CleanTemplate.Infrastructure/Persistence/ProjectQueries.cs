using CleanTemplate.Application.Common;
using CleanTemplate.Application.Projects;
using CleanTemplate.Domain.Projects;
using Microsoft.EntityFrameworkCore;

namespace CleanTemplate.Infrastructure.Persistence;

internal class ProjectQueries(AppDbContext db) : IProjectQueries
{
    public Task<ProjectDetails?> GetAsync(Guid id, CancellationToken ct) => db.Projects
        .AsNoTracking()
        .Where(p => p.Id == id)
        .Select(p => new ProjectDetails(p.Id, p.Name, p.IsArchived, p.CreatedAt,
            p.WorkItems.OrderBy(i => i.Title).ThenBy(i => i.Id)
                .Select(i => new WorkItemDto(i.Id, i.Title, i.Status.ToString())).ToList()))
        .SingleOrDefaultAsync(ct);

    public async Task<PagedResult<ProjectSummary>> ListAsync(int page, int pageSize, bool includeArchived, CancellationToken ct)
    {
        var projects = db.Projects.AsNoTracking().Where(p => includeArchived || !p.IsArchived);

        var items = await projects
            .OrderBy(p => p.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProjectSummary(p.Id, p.Name, p.IsArchived,
                p.WorkItems.Count, p.WorkItems.Count(i => i.Status == WorkItemStatus.Done)))
            .ToListAsync(ct);

        return new PagedResult<ProjectSummary>(items, page, pageSize, await projects.CountAsync(ct));
    }
}
