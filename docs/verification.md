# Verification

- **C# changes:** Run `dotnet build PlantManagement.slnx` from the repository root.
- **API changes:** Start `dotnet run --project src/Hosts/WebApi` and exercise the affected route through `/swagger`. For plant creation, send a POST to `/v1/plants` and confirm a GET on the same route returns the plant before restarting the host.
- **MVC changes:** Start `dotnet run --project src/Hosts/WebApplicationMvc` and open the affected page. Check the user action you changed.
- **Documentation changes:** Check relative links. For new pages, add a link in [the docs index](README.md) and include the file in the solution's `docs` folder.

<!-- Add test project commands here when automated tests are introduced. -->
