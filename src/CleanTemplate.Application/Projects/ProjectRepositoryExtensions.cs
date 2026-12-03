using CleanTemplate.Application.Common;
using CleanTemplate.Domain.Projects;

namespace CleanTemplate.Application.Projects;

internal static class ProjectRepositoryExtensions
{
    public static async Task<Project> GetRequiredAsync(this IProjectRepository projects, Guid id, CancellationToken ct) =>
        await projects.GetAsync(id, ct) ?? throw new NotFoundException("Project", id);

    public static void EnsureHasItem(this Project project, Guid workItemId)
    {
        if (project.WorkItems.All(item => item.Id != workItemId))
        {
            throw new NotFoundException("Work item", workItemId);
        }
    }
}
