# Clean Architecture + CQRS Template

[![CI](https://github.com/lalwanimihir/clean-architecture-cqrs/actions/workflows/ci.yml/badge.svg)](https://github.com/lalwanimihir/clean-architecture-cqrs/actions/workflows/ci.yml)
![.NET 10 LTS](https://img.shields.io/badge/.NET-10.0%20LTS-512BD4)
![License: MIT](https://img.shields.io/badge/license-MIT-green)

A starting point for .NET 10 APIs. The code is split into four layers, and changing data is kept separate from reading it.

The example is a small project tracker: create a project, add work items, finish them, then archive the project.

| Topic | Tool |
|---|---|
| Commands and queries | MediatR |
| Input checks | FluentValidation, run automatically before each handler |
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
Contains one command or query for each action, plus validators.
- It decides the steps: load, change, save.
- It knows Domain, but not EF Core or HTTP.

### Infrastructure: the database
Contains the EF Core code behind the Application interfaces.
- It turns database errors, such as a duplicate name, into errors that Application understands.

### API: the web
Contains the endpoints, error responses, logging and startup.
- Endpoints only turn HTTP into a command or query.
- It knows Infrastructure only to connect everything at startup.

## How a request travels

```mermaid
sequenceDiagram
    participant C as Client
    participant E as Endpoint
    participant L as LoggingBehavior
    participant V as ValidationBehavior
    participant H as Handler
    participant D as Project
    participant R as Repository
    C->>E: POST /api/projects/{id}/archive
    E->>L: ArchiveProjectCommand
    L->>V: start timer
    V->>H: input is valid
    H->>R: load project
    H->>D: Archive()
    D->>D: check rules
    H->>R: save
    E-->>C: 204 No Content
```

## CQRS: writing and reading are separate

| | Commands (write) | Queries (read) |
|---|---|---|
| Example | `ArchiveProjectCommand` | `ListProjectsQuery` |
| Goes through | `IProjectRepository` | `IProjectQueries` |
| Loads | The whole project, so all rules run | Only the fields that are needed |
| Change tracking | On | Off |

Both sides use the same database. That keeps it simple, and the code is still separate.

## Errors

`ApiExceptionHandler` turns errors into standard problem responses:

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
| `ValidationTests` | Bad input never reaches a handler |
| `DependencyRuleTests` | The layers follow the dependency rule |
| `ProjectsApiTests` | The real API with SQLite: full flow, errors, paging, two people editing at once |

## Design decisions and trade-offs

- **Four projects.** The compiler helps enforce the layers. For a very small app, this is more code than you need.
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
├── CleanTemplate.Application     Commands, queries, validators, behaviors
├── CleanTemplate.Infrastructure  EF Core
└── CleanTemplate.Api             Endpoints, errors, startup
tests/
├── CleanTemplate.UnitTests
└── CleanTemplate.IntegrationTests
```

## License
[MIT](LICENSE) © Mihir Lalwani
