# Verification

- **C# changes:** Run `dotnet build PlantManagement.slnx` from the repository root.
- **Database:** Install SQL Server LocalDB, run `dotnet tool restore`, then use the two migration commands below after model changes. Both hosts apply pending migrations on startup.
- **API changes:** Start `dotnet run --project src/Hosts/WebApi` and exercise the affected route through `/swagger`. Create a record, restart the host, and confirm a GET returns it.
- **MVC changes:** Start `dotnet run --project src/Hosts/WebApplicationMvc` and exercise the changed action. Verify that labels and validation messages are in Persian (فارسی) and that navigation and form fields follow the right-to-left (RTL) layout.
- **Documentation changes:** Check relative links. For new pages, add a link in [the docs index](README.md) and include the file in the solution's `docs` folder.

## Migrations

```powershell
dotnet ef migrations add ChangeName --project src/Modules/Plant/Plant.Infrastructure --startup-project src/Hosts/WebApi --context PlantDbContext --output-dir Persistence/Migrations
dotnet ef migrations add ChangeName --project src/Modules/Propagation/Propagation.Infrastructure --startup-project src/Hosts/WebApi --context PropagationDbContext --output-dir Persistence/Migrations
```

Use the module project that owns the model in the `--project` argument. A custom connection string can be supplied with the `ConnectionStrings__DefaultConnection` environment variable.

<!-- Add test project commands here when automated tests are introduced. -->
