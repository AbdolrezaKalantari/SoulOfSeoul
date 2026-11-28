using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace SoulOfSeoul.Infrastructure.AppContext
{
    public class SoulOfSeoulContextFactoryContext : IDesignTimeDbContextFactory<SoulOfSeoulContext>
    {
        public SoulOfSeoulContext CreateDbContext(string[] args)
        {
            var webProjectPath = Path.GetFullPath(
                Path.Combine(global::System.AppContext.BaseDirectory, "..", "..", "..", "..", "SoulOfSeoul.WebApp"));
            var environment = global::System.Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";

            var configuration = new ConfigurationBuilder()
                .SetBasePath(webProjectPath)
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile($"appsettings.{environment}.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<SoulOfSeoulContext>();
            optionsBuilder.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));

            return new SoulOfSeoulContext(optionsBuilder.Options);
        }
    }
}
