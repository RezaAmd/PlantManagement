# Repository Guidelines

## Project Structure

PlantManagement is a .NET 10 modular monolith. Work in the module that owns the feature under `src/Modules/`. In Plant and Propagation, put entities in `Domain`, DTOs in `Contract`, commands and queries in `Application`, and EF Core contexts and service registration in `Infrastructure`. Keep each request beside its handler, as in `Plant.Application/Plants/Commands/Add/`.

Use `src/BuildingBlocks/SharedKernel.*` for abstractions or behavior shared across modules, such as the mediator and exception middleware. API routes live in `src/Hosts/WebApi/Endpoints/`. MVC controllers, Razor views, and static assets live under `src/Hosts/WebApplicationMvc/` in `Controllers/`, `Views/`, and `wwwroot/`, respectively.

## Build and Run

Run these commands from the repository root with the .NET 10 SDK:

- `dotnet build PlantManagement.slnx` restores dependencies and compiles the solution.
- `dotnet run --project src/Hosts/WebApi` starts the API. Open `/swagger` on the reported address to exercise endpoints.
- `dotnet run --project src/Hosts/WebApplicationMvc` starts the MVC host.

## Coding Style and Naming

Use four spaces for C# indentation, file-scoped namespaces, and braces on separate lines. Match filenames to types. Use PascalCase for types and methods, camelCase for parameters and locals, and an `I` prefix for interfaces. Follow existing names such as `PlantEntity`, `PlantDto`, and `GetPlantListQueryHandler`. Pass the request's `CancellationToken` through handlers to database calls. No repository-specific formatter is configured.

## Testing

The solution has no test projects, prescribed test framework, or coverage threshold. Build the solution and exercise the changed behavior. For a plant creation change, submit a plant through `POST /v1/plants`, then verify it appears in `GET /v1/plants` before restarting the host: the Plant module uses an in-memory database.

## Commits and Pull Requests

Recent commits use short, lowercase subjects, often with an emoji and module name. Follow that pattern when useful, for example: `🌱 propagation: validate stage quantity.` In a pull request, describe the behavior change, name the affected module or host, and list the checks performed. Link the relevant issue when available and include screenshots for visible MVC changes.
