# Clean Architecture + CQRS Template

[![CI](https://github.com/lalwanimihir/clean-architecture-cqrs/actions/workflows/ci.yml/badge.svg)](https://github.com/lalwanimihir/clean-architecture-cqrs/actions/workflows/ci.yml)
![.NET 10 LTS](https://img.shields.io/badge/.NET-10.0%20LTS-512BD4)
![License: MIT](https://img.shields.io/badge/license-MIT-green)

A starting point for .NET 10 APIs. The code is split into four layers, and changing data is kept separate from reading it.

The example is a small project tracker: create a project, add work items, finish them, then archive the project.

| Topic | Tool |
|---|---|
| Endpoints | FastEndpoints, one class for each endpoint |
| Input checks | FastEndpoints validators, built on FluentValidation |
| Mapping | FastEndpoints mappers |
| Commands and queries | MediatR |
| Database | EF Core with SQLite |
| Logging | Serilog |
| API documentation | OpenAPI with Swagger UI |
| Tests | NUnit and FluentAssertions |

## The dependency rule

**Inner layers never know about outer layers.** Business rules don't depend on the database or the web, so either one can change without touching the rules.

```mermaid
flowchart LR
    Api --> Application
    Api --> Infrastructure
    Infrastructure --> Application
    Application --> Domain
```

An arrow means "uses". `DependencyRuleTests` fails if someone breaks this rule.

Application still needs to save data. It defines an interface, such as `IProjectRepository`, and Infrastructure provides the code behind it. The arrow keeps pointing inward.

## The four layers

### Domain: the business rules
Contains `Project` and `WorkItem`. It uses nothing but .NET itself.
- Every change goes through `Project`, so its rules cannot be skipped.
- Example rule: a project with unfinished work cannot be archived.

### Application: what the app can do
Contains one command or query for each action, plus a behavior that logs each one.
- It decides the steps: load, change, save.
- It knows Domain, but not EF Core or HTTP.

### Infrastructure: the database
Contains the EF Core code behind the Application interfaces.
- It turns database errors, such as a duplicate name, into errors that Application understands.

### API: the web
Contains the endpoints, validators, mappers, error responses, logging setup and startup.
- Each endpoint has one file with its request, response, validator and mapper. Simple endpoints need only some of these.
- Endpoints only turn HTTP into a command or query.
- It knows Infrastructure only to connect everything at startup.

## How a request travels

```mermaid
sequenceDiagram
    participant C as Client
    participant V as Validator
    participant E as Endpoint
    participant M as Mapper
    participant L as LoggingBehavior
    participant H as Handler
    participant D as Project
    participant R as Repository
    C->>V: POST /api/projects/{id}/work-items
    V->>E: input is valid
    E->>M: request
    M-->>E: AddWorkItemCommand
    E->>L: send command
    L->>H: start timer
    H->>R: load project
    H->>D: AddWorkItem()
    D->>D: check rules
    H->>R: save
    E-->>C: 201 Created
```

If the input is not valid, FastEndpoints answers with 400 and the endpoint never runs.

### Validator and mapper

```csharp
public class CreateProjectValidator : Validator<CreateProjectRequest>
{
    public CreateProjectValidator() => RuleFor(r => r.Name).NotEmpty().MaximumLength(Project.MaxNameLength);
}

public class CreateProjectMapper : RequestMapper<CreateProjectRequest, CreateProjectCommand>
{
    public override CreateProjectCommand ToEntity(CreateProjectRequest r) => new(r.Name);
}
```

FastEndpoints finds the validator by itself. The mapper is used in the endpoint as `Map`.

## CQRS: writing and reading are separate

| | Commands (write) | Queries (read) |
|---|---|---|
| Example | `ArchiveProjectCommand` | `ListProjectsQuery` |
| Goes through | `IProjectRepository` | `IProjectQueries` |
| Loads | The whole project, so all rules run | Only the fields that are needed |
| Change tracking | On | Off |

Both sides use the same database. That keeps it simple, and the code is still separate.

## Errors

FastEndpoints handles invalid input. `ApiExceptionHandler` handles the rest. All errors are standard problem responses:

| What happened | Status |
|---|---|
| Invalid input | 400 |
| Not found | 404 |
| A business rule was broken, or a name is taken | 409 |
| Someone else changed the project first | 409 |
| Anything unexpected | 500, without private details |

## Run it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```bash
git clone https://github.com/lalwanimihir/clean-architecture-cqrs.git
cd clean-architecture-cqrs
dotnet run --project src/CleanTemplate.Api
```

Open **http://localhost:5100/swagger**. You can also use [`CleanTemplate.Api.http`](src/CleanTemplate.Api/CleanTemplate.Api.http).

## Use it as a template

```bash
dotnet new install .
dotnet new clean-cqrs -n MyShop
```

This creates a new solution with every `CleanTemplate` renamed to `MyShop`.

## API

| Method | Endpoint | What it does |
|---|---|---|
| GET | `/api/projects` | List projects, in pages |
| GET | `/api/projects/{id}` | One project with its work items |
| POST | `/api/projects` | Create a project |
| POST | `/api/projects/{id}/work-items` | Add a work item |
| POST | `/api/projects/{id}/work-items/{workItemId}/start` | Start a work item |
| POST | `/api/projects/{id}/work-items/{workItemId}/complete` | Finish a work item |
| POST | `/api/projects/{id}/archive` | Archive a project |

## Tests

```bash
dotnet test
```

| Suite | What it proves |
|---|---|
| `ProjectTests` | The business rules, without a database |
| `CreateProjectHandlerTests` | The handler saves projects and refuses taken names |
| `ValidationTests` | The validators accept good input and refuse bad input |
| `MapperTests` | The mappers copy every field |
| `DependencyRuleTests` | The layers follow the dependency rule |
| `ProjectsApiTests` | The real API with SQLite: full flow, errors, paging, two people editing at once |

## Design decisions and trade-offs

- **Four projects.** The compiler helps enforce the layers. For a very small app, this is more code than you need.
- **FastEndpoints instead of controllers.** Each endpoint is small and easy to find. The cost is one more library to learn.
- **Validators in the API layer.** They check web requests, before any command is made. Code that sends a command another way skips them, but the Domain rules still apply.
- **Mappers written by hand.** The compiler checks them, and the API can change without changing Application.
- **MediatR next to FastEndpoints.** It keeps commands and queries out of the web layer. FastEndpoints has its own command bus, but using it would make Application depend on it.
- **MediatR 12.5.** It is under the Apache licence. Versions 13 and up use a commercial licence.
- **Interfaces instead of `DbContext` in Application.** Application stays free of EF Core. The cost is a little more code.
- **Rules are checked twice.** Validators give friendly messages. Domain checks make sure a rule always holds.
- **Exceptions for expected errors.** Handlers stay short. A result type would be more explicit, but adds code everywhere.
- **Version check on projects.** If two people save at once, the second one gets a 409 instead of overwriting the first.
- **SQLite and `EnsureCreated`.** One command starts it. A real app would use migrations and a server database.
- **No login.** It is left out on purpose. Add it before using this for a real app.

## Project structure

```
src/
├── CleanTemplate.Domain          Business rules
├── CleanTemplate.Application     Commands, queries, logging behavior
├── CleanTemplate.Infrastructure  EF Core
└── CleanTemplate.Api             Endpoints, validators, mappers, errors, startup
tests/
├── CleanTemplate.UnitTests
└── CleanTemplate.IntegrationTests
```

## License
[MIT](LICENSE) © Mihir Lalwani
