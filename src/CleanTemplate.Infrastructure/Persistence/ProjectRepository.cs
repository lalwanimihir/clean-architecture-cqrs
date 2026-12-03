using CleanTemplate.Application.Common;
using CleanTemplate.Application.Projects;
using CleanTemplate.Domain.Projects;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CleanTemplate.Infrastructure.Persistence;

internal class ProjectRepository(AppDbContext db) : IProjectRepository
{
    private const int UniqueConstraintFailed = 2067;

    public Task<Project?> GetAsync(Guid id, CancellationToken ct) =>
        db.Projects.Include(p => p.WorkItems).SingleOrDefaultAsync(p => p.Id == id, ct);

    public Task<bool> NameExistsAsync(string name, CancellationToken ct) => db.Projects.AnyAsync(p => p.Name == name, ct);

    public void Add(Project project) => db.Projects.Add(project);

    public async Task SaveAsync(CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException("The project was just changed by someone else. Load it and try again.");
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteExtendedErrorCode: UniqueConstraintFailed })
        {
            // Two requests can pass the name check together. The unique index stops the second one.
            throw new ConflictException("A project with this name already exists.");
        }
    }
}
