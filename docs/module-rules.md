# Module Rules

- Keep a feature in the module that owns it. For example, adding a plant belongs in `src/Modules/Plant/`; recording a propagation stage belongs in `src/Modules/Propagation/`.
- Keep HTTP routing in the host and use a command or query for the application work. For a plant creation example, follow `PlantsEndpoint` in WebApi to `AddPlantCommandHandler` in Plant.Application.
- In handlers, use the module's database abstraction (for example, `IPlantDbContext`) and pass the request's cancellation token to database calls.
- Keep table mappings in the owning module's `Infrastructure/Persistence/Configurations/` directory. Add a migration to that infrastructure project whenever a mapped entity changes.
- Keep module-specific behavior out of `src/BuildingBlocks/`. Use that directory for code shared across modules.

<!-- Add domain rules here as they are agreed, with one concrete example per rule. -->
