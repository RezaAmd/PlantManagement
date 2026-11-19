# Plant Management MVP Scope

The MVP validates the core workflow for cataloguing plants and tracking their propagation from an initial batch through named stages. Only the Plant and Propagation modules are active.

## User flows and acceptance criteria

### Create and list plants

1. `POST /v1/plants` accepts a plant name, scientific name, and optional description.
2. A blank name or scientific name is rejected.
3. A successful and an unsuccessful response are both clear to the caller.
4. `GET /v1/plants` returns the created plant.
5. A created plant remains available after the API restarts.

### Create and list propagation batches

1. `POST /v1/propagation-batches` accepts a propagation method, an initial stage title, and optional plant and description values.
2. A blank initial stage title is rejected.
3. Creating a batch also stores its initial stage.
4. `GET /v1/propagation-batches` returns the created batch and its persisted values.
5. A created batch remains available after the API restarts.

### Add a propagation stage

1. `POST /v1/propagation-batches/{batchId}/stages` accepts a stage title and optional description.
2. A blank title is rejected.
3. A missing batch returns a not-found response and does not create a stage.
4. A valid request adds the stage to the selected batch and persists it.

## MVP constraints

- Store data in one SQL Server database with separate `plant` and `propagation` schemas.
- Keep EF mappings and migration history inside the module that owns each schema.
- Keep the modules in the existing modular-monolith structure.
- Use GUID identifiers and Unix timestamp values already used by the domain models.
- Prefer clear validation and error responses over full CRUD coverage.

## Out of scope

User accounts, authorization, advanced reporting, batch status workflows, production quantities, Care, Catalog, Facility, Inventory, mobile applications, and deployment automation are not part of the initial MVP.

## Definition of done

The MVP is ready for a walkthrough when the flows above work against persistent storage, migrations apply cleanly, and the API builds without errors. Manual verification must include a restart between creation and listing.
