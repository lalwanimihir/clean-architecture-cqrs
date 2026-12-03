using CleanTemplate.Application.Common;

namespace CleanTemplate.Application.Projects;

/// <summary>Read side: returns only the fields a screen needs, without loading domain objects.</summary>
public interface IProjectQueries
{
    Task<ProjectDetails?> GetAsync(Guid id, CancellationToken ct);

    Task<PagedResult<ProjectSummary>> ListAsync(int page, int pageSize, bool includeArchived, CancellationToken ct);
}

public record ProjectSummary(Guid Id, string Name, bool IsArchived, int TotalItems, int DoneItems);

public record WorkItemDto(Guid Id, string Title, string Status);

public record ProjectDetails(
    Guid Id, string Name, bool IsArchived, DateTime CreatedAt, IReadOnlyList<WorkItemDto> WorkItems);
