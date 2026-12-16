using Heizungskonfigurator.Context;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddDbContext<HeizungskonfiguratorContext>(options =>
    HeizungskonfiguratorContext.ConfigureOracle(options, builder.Configuration));

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddOpenApi();
}

var app = builder.Build();

app.UseExceptionHandler();
app.UseHttpsRedirection();

// Ohne ermittelbaren HTTPS-Port lässt die Umleitung HTTP-Anfragen sonst passieren.
app.Use(async (context, next) =>
{
    if (!context.Request.IsHttps)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        return;
    }

    await next(context);
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi("/swagger/{documentName}/swagger.json");
}

app.MapControllers();
app.Run();
