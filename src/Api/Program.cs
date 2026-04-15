using Api.Extensions;
using Application;
using Infrastructure;
using Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// ------------------------------------------------------------------
// Service registration
// ------------------------------------------------------------------

// OpenAPI (Swagger) document generation
builder.Services.AddOpenApi();

// Application layer: NanoMediator + FluentValidation + pipeline behaviors
builder.Services.AddApplication();

// Infrastructure layer: EF Core (PostgreSQL) + repositories
builder.Services.AddInfrastructure(builder.Configuration);

// Auto-discover and register all IEndpoint implementations
builder.Services.AddEndpoints(typeof(Program).Assembly);

var app = builder.Build();

// ------------------------------------------------------------------
// Middleware pipeline
// ------------------------------------------------------------------

if (app.Environment.IsDevelopment())
{
    // Scalar API reference UI at /scalar/v1
    app.MapOpenApi();
    app.MapScalarApiReference();

    // Auto-apply EF migrations on startup (development only).
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
}

// Configure error detail visibility based on environment
ApiResultHelper.Configure(app.Environment);

app.UseHttpsRedirection();

// Map all auto-discovered endpoints
app.MapEndpoints();

app.Run();
