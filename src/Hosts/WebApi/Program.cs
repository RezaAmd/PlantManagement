using Microsoft.OpenApi;
using Plant.Infrastructure;
using Media.Infrastructure;
using Production.Infrastructure;
using SharedKernel.Infrastructure;
using WebApi.Endpoints;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddMediaModule(builder.Configuration);

// Add services to the container.
//builder.Services
//    .AddScoped<IHttpUserContext, HttpUserContext>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Plant management Api",
        Version = "v1",
        Description = "Vertical-slice friendly modular monolith API (skeleton)."
    });
});

builder.Services
    .AddPlantModule(builder.Configuration)
    .AddPropagationModule(builder.Configuration)
    ;

builder.Services.AddGlobalException();

var app = builder.Build();

app.UseGlobalException();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Desk Api v1");
});

app.UseHttpsRedirection();

//app.UseAuthentication();
//app.UseAuthorization();

app.MapPlantsEndpoint();
app.MapPropagationBatchEndpoints();

await app.Services.MigratePlantDatabaseAsync();
await app.Services.MigrateMediaDatabaseAsync();
await app.Services.MigratePropagationDatabaseAsync();

await app.RunAsync();
