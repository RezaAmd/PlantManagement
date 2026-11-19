# Repository Guidelines

## Project Structure

PlantManagement is a .NET 10 modular monolith. Work in the module that owns the feature under `src/Modules/`. In Plant and Propagation, put entities in `Domain`, DTOs in `Contract`, commands and queries in `Application`, and EF Core contexts and service registration in `Infrastructure`. Keep each request beside its handler, as in `Plant.Application/Plants/Commands/Add/`.

Database mappings live in each infrastructure project's `Persistence/Configurations/` directory. Plant uses the `plant` schema and Propagation uses the `propagation` schema in one SQL Server database.

Use `src/BuildingBlocks/SharedKernel.*` for abstractions or behavior shared across modules, such as the mediator and exception middleware. API routes live in `src/Hosts/WebApi/Endpoints/`. MVC controllers, Razor views, and static assets live under `src/Hosts/WebApplicationMvc/` in `Controllers/`, `Views/`, and `wwwroot/`, respectively.

The `WebApplicationMvc` user interface is Persian (فارسی) and uses a right-to-left (RTL) layout. Write labels, buttons, and validation messages in Persian. Use `lang="fa"` and `dir="rtl"` on the shared layout's root HTML element so pages inherit both settings.

## Build and Run

Run these commands from the repository root with the .NET 10 SDK and SQL Server LocalDB:

- `dotnet tool restore` installs the pinned EF Core CLI.
- `dotnet build PlantManagement.slnx` restores dependencies and compiles the solution.
- `dotnet run --project src/Hosts/WebApi` starts the API and applies pending Plant and Propagation migrations. Open `/swagger` on the reported address to exercise endpoints.
- `dotnet run --project src/Hosts/WebApplicationMvc` starts the MVC host.

The default connection points to LocalDB database `PlantManagement`. Override it with `ConnectionStrings__DefaultConnection`.

## Coding Style and Naming

Use four spaces for C# indentation, file-scoped namespaces, and braces on separate lines. Match filenames to types. Use PascalCase for types and methods, camelCase for parameters and locals, and an `I` prefix for interfaces. Follow existing names such as `PlantEntity`, `PlantDto`, and `GetPlantListQueryHandler`. Pass the request's `CancellationToken` through handlers to database calls. No repository-specific formatter is configured.

## Testing

The solution has no test projects, prescribed test framework, or coverage threshold. Build the solution and exercise the changed behavior. For persistence changes, create a record, restart the host, and verify the record remains. Detailed database commands are in `docs/verification.md`.

## Commits and Pull Requests

Recent commits use short, lowercase subjects, often with an emoji and module name. Follow that pattern when useful, for example: `🌱 propagation: validate stage quantity.` In a pull request, describe the behavior change, name the affected module or host, and list the checks performed. Link the relevant issue when available and include screenshots for visible MVC changes.
