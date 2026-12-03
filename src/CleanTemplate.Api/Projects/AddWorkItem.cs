using CleanTemplate.Application.Projects.Commands;
using CleanTemplate.Domain.Projects;
using FastEndpoints;
using FluentValidation;
using MediatR;

namespace CleanTemplate.Api.Projects;

/// <param name="Id">The project id. It always comes from the URL, even if the body has another one.</param>
public record AddWorkItemRequest([property: RouteParam] Guid Id, string Title);

public class AddWorkItemValidator : Validator<AddWorkItemRequest>
{
    public AddWorkItemValidator() => RuleFor(r => r.Title).NotEmpty().MaximumLength(WorkItem.MaxTitleLength);
}

public class AddWorkItemMapper : RequestMapper<AddWorkItemRequest, AddWorkItemCommand>
{
    public override AddWorkItemCommand ToEntity(AddWorkItemRequest r) => new(r.Id, r.Title);
}

public class AddWorkItemEndpoint(ISender sender) : Endpoint<AddWorkItemRequest, CreatedResponse, AddWorkItemMapper>
{
    public override void Configure()
    {
        Post("{id:guid}/work-items");
        Group<ProjectsGroup>();
        Description(d => d
            .Accepts<AddWorkItemRequest>("application/json")
            .Produces<CreatedResponse>(201)
            .ProducesValidationProblem()
            .ProducesProblem(404)
            .ProducesProblem(409), clearDefaults: true);
    }

    public override async Task HandleAsync(AddWorkItemRequest req, CancellationToken ct)
    {
        var workItemId = await sender.Send(Map.ToEntity(req), ct);
        await Send.CreatedAtAsync<GetProjectEndpoint>(new { id = req.Id }, new CreatedResponse(workItemId), cancellation: ct);
    }
}
