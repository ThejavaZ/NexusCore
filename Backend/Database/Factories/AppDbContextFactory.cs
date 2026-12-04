using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Backend.DbContexts;
using Laranet.EntityFrameworkCore.Extensions;

namespace Backend.Factories;

public sealed class AppDbContextFactory
    : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        var connectionString = Environment.GetEnvironmentVariable(
            "ConnectionStrings__AppDbContext")
            ?? throw new InvalidOperationException(
                "Set the ConnectionStrings__AppDbContext environment variable before running design-time commands.");

        optionsBuilder
        .UseSqlServer(connectionString)
        .AddLaranetAuditing()
        .AddLaranetSoftDelete();

        return new AppDbContext(optionsBuilder.Options);
    }
}
