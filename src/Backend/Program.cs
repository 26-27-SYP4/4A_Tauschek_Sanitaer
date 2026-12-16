using Backend.Services;
using Heizungskonfigurator.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<HeizungskonfiguratorContext>(options =>
    options.UseOracle(builder.Configuration.GetConnectionString("HeizungskonfiguratorOracle")
        ?? throw new InvalidOperationException(
            "Der ConnectionString 'HeizungskonfiguratorOracle' fehlt in appsettings.json.")));

builder.Services.AddScoped<ICatalogService, CatalogService>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:4200", "http://localhost:4201")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors();
app.MapControllers();

app.Run();
