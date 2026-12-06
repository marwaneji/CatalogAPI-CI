
//using CatalogAPI.Models;
using catalogAPI_Marwa.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;

namespace IntegrationTests.Fixtures
{
    public class CustomWebApplicationFactory
        : WebApplicationFactory<Program>
    {
        // Base de données réservée aux tests
        // public const string TestConnectionString =
        // "Server=(localdb)\\localdbtest;Database=CatalogDB_Test;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

        public static readonly string TestConnectionString =
    Environment.GetEnvironmentVariable("TEST_CONNECTION_STRING")
    ??
    "Server=(localdb)\\localdbtest;Database=CatalogDB_Test;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";
        protected override void ConfigureWebHost(
            IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // 1. Supprimer l'ancienne configuration du DbContext
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType ==
                    typeof(DbContextOptions<CatalogDbContext>));

                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                // 2. Utiliser la base de données de test
                services.AddDbContext<CatalogDbContext>(options =>
                {
                    options.UseSqlServer(TestConnectionString);
                });

                // 3. Créer la base et appliquer les migrations
                var sp = services.BuildServiceProvider();

                using var scope = sp.CreateScope();

                var db = scope.ServiceProvider
                    .GetRequiredService<CatalogDbContext>();

                db.Database.Migrate();
            });
        }
    }
}
