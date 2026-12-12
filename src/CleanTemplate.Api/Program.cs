using CleanTemplate.Api.Endpoints;
using CleanTemplate.Api.ErrorHandling;
using CleanTemplate.Infrastructure;
using CleanTemplate.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.AddHealthChecks();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // En desarrollo la base se crea/actualiza sola. En producción la migración
    // es un paso explícito del despliegue.
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.MigrateAsync();

    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();

app.MapTaskEndpoints();
app.MapHealthChecks("/health");

app.Run();

/// <summary>Punto de entrada expuesto para que los tests usen WebApplicationFactory.</summary>
public partial class Program;
