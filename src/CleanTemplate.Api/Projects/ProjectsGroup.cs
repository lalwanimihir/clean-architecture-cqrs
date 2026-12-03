using FastEndpoints;

namespace CleanTemplate.Api.Projects;

/// <summary>Shared settings of all project endpoints. FastEndpoints requires login unless told otherwise.</summary>
public sealed class ProjectsGroup : Group
{
    public ProjectsGroup() => Configure("api/projects", group => group.AllowAnonymous());
}

public record CreatedResponse(Guid Id);
