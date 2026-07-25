using Microsoft.EntityFrameworkCore;
using Photiphy.Api.Middleware;
using Photiphy.Application;
using Photiphy.Infrastructure;
using Photiphy.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Must be first so it wraps the entire downstream pipeline.
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Apply pending EF Core migrations on startup so the container is ready to serve.
await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await dbContext.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();
app.MapControllers();

app.Run();
