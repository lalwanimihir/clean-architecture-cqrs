using CleanTemplate.Domain.Projects;

namespace CleanTemplate.Application.Projects;

/// <summary>Write side: loads and saves whole projects, so the domain rules always run.</summary>
public interface IProjectRepository
{
    Task<Project?> GetAsync(Guid id, CancellationToken ct);

    Task<bool> NameExistsAsync(string name, CancellationToken ct);

    void Add(Project project);

    /// <exception cref="Common.ConflictException">Someone else changed the data first.</exception>
    Task SaveAsync(CancellationToken ct);
}
