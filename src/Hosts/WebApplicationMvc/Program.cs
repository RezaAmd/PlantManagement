using Plant.Infrastructure;
using Media.Infrastructure;
using Production.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddMediaModule(builder.Configuration);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddPlantModule(builder.Configuration);
builder.Services.AddPropagationModule(builder.Configuration);

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

await app.Services.MigratePlantDatabaseAsync();
await app.Services.MigrateMediaDatabaseAsync();
await app.Services.MigratePropagationDatabaseAsync();

app.Run();
