using CleanTemplate.Application.Projects.Commands;
using CleanTemplate.Domain.Projects;
using FastEndpoints;
using FluentValidation;
using MediatR;

namespace CleanTemplate.Api.Projects;

public record CreateProjectRequest(string Name);

public class CreateProjectValidator : Validator<CreateProjectRequest>
{
    public CreateProjectValidator() => RuleFor(r => r.Name).NotEmpty().MaximumLength(Project.MaxNameLength);
}

public class CreateProjectMapper : RequestMapper<CreateProjectRequest, CreateProjectCommand>
{
    public override CreateProjectCommand ToEntity(CreateProjectRequest r) => new(r.Name);
}

public class CreateProjectEndpoint(ISender sender) : Endpoint<CreateProjectRequest, CreatedResponse, CreateProjectMapper>
{
    public override void Configure()
    {
        Post("");
        Group<ProjectsGroup>();
        Description(d => d
            .Accepts<CreateProjectRequest>("application/json")
            .Produces<CreatedResponse>(201)
            .ProducesValidationProblem()
            .ProducesProblem(409), clearDefaults: true);
    }

    public override async Task HandleAsync(CreateProjectRequest req, CancellationToken ct)
    {
        var id = await sender.Send(Map.ToEntity(req), ct);
        await Send.CreatedAtAsync<GetProjectEndpoint>(new { id }, new CreatedResponse(id), cancellation: ct);
    }
}
