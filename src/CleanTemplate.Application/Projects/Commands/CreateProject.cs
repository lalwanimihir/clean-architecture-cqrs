using CleanTemplate.Application.Common;
using CleanTemplate.Domain.Projects;
using FluentValidation;
using MediatR;

namespace CleanTemplate.Application.Projects.Commands;

public record CreateProjectCommand(string Name) : IRequest<Guid>;

public class CreateProjectValidator : AbstractValidator<CreateProjectCommand>
{
    public CreateProjectValidator() => RuleFor(c => c.Name).NotEmpty().MaximumLength(Project.MaxNameLength);
}

public class CreateProjectHandler(IProjectRepository projects, TimeProvider clock)
    : IRequestHandler<CreateProjectCommand, Guid>
{
    public async Task<Guid> Handle(CreateProjectCommand command, CancellationToken cancellationToken)
    {
        var project = Project.Create(command.Name, clock.GetUtcNow().UtcDateTime);
        if (await projects.NameExistsAsync(project.Name, cancellationToken))
        {
            throw new ConflictException($"A project named '{project.Name}' already exists.");
        }

        projects.Add(project);
        await projects.SaveAsync(cancellationToken);
        return project.Id;
    }
}
