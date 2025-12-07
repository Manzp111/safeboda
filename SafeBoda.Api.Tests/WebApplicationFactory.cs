using System;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SafeBoda.Infrastructure;
using SafeBoda.Core;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Ensure the app runs in the Test environment so Program.cs picks InMemory DB
        builder.UseEnvironment("Test");

        builder.ConfigureServices(services =>
        {
            // Remove existing registrations for the app DbContext and its options (SQL Server)
            var contextOptionsDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<SafeBodaDbContext>));

            if (contextOptionsDescriptor != null)
            {
                services.Remove(contextOptionsDescriptor);
            }

            var contextDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(SafeBodaDbContext));

            if (contextDescriptor != null)
            {
                services.Remove(contextDescriptor);
            }

            // Register InMemory provider for tests
            services.AddDbContext<SafeBodaDbContext>(options =>
            {
                options.UseInMemoryDatabase("TestDb");
            });

            // Build a temporary service provider and initialize the DB using a standalone InMemory context
            var sp = services.BuildServiceProvider();

            // Create standalone options for the in-memory DB so we don't trigger EF provider conflicts
            var options = new DbContextOptionsBuilder<SafeBodaDbContext>()
                .UseInMemoryDatabase("TestDb")
                .Options;

            using (var db = new SafeBodaDbContext(options))
            {
                db.Database.EnsureDeleted();
                db.Database.EnsureCreated();

                if (!db.Trips.Any())
                {
                    db.Trips.Add(new Trip
                    {
                        Id = Guid.NewGuid(),
                        RiderId = Guid.NewGuid(),
                        DriverId = Guid.NewGuid(),
                        Start = new Location(),
                        End = new Location(),
                        Fare = 5000,
                        RequestTime = DateTime.UtcNow
                    });
                    db.SaveChanges();
                }
            }
        });
    }
}
