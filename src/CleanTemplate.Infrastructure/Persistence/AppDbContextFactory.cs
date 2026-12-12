using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CleanTemplate.Infrastructure.Persistence;

/// <summary>
/// Permite ejecutar <c>dotnet ef</c> sin levantar la API. Solo se usa en diseño.
/// </summary>
public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("Data Source=cleantemplate.db")
            .Options;

        return new AppDbContext(options);
    }
}
