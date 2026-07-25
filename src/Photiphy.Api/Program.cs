using Microsoft.EntityFrameworkCore;
using Photiphy.Api.Authentication;
using Photiphy.Api.Middleware;
using Photiphy.Api.Services;
using Photiphy.Application;
using Photiphy.Application.Common.Interfaces;
using Photiphy.Infrastructure;
using Photiphy.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddKeycloakAuthentication(builder.Configuration);

// Backs IUserContext with the current request's ClaimsPrincipal.
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserContext, UserContext>();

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

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
