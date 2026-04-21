using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using Timemula.Domain;

namespace Timemula.Persistence;

public class TimemulaDbContextFactory : IDesignTimeDbContextFactory<TimemulaDbContext>
{
    public TimemulaDbContext CreateDbContext(string[] args)
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";
        var basePath = Path.Combine(Directory.GetCurrentDirectory(), "../Timemula.WebApi");

        var configuration = new ConfigurationBuilder()
              .SetBasePath(basePath)
              .AddJsonFile("appsettings.json")
              .AddJsonFile($"appsettings.{environment}.json", optional: true)
              .Build();

        var optionsBuilder = new DbContextOptionsBuilder<TimemulaDbContext>();
        optionsBuilder.UseNpgsql(configuration.GetConnectionString("DefaultConnectionString"));

        return new TimemulaDbContext(optionsBuilder.Options);
    }
}
