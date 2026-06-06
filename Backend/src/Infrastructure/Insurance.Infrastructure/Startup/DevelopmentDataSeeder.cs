using Insurance.Domain.Entities;
using Insurance.Domain.Enums;
using Insurance.Domain.ValueObjects;
using Insurance.Infrastructure.Identity;
using Insurance.Infrastructure.Persistence.Mongo;
using Insurance.Infrastructure.Persistence.Mongo.Documents;
using Insurance.Infrastructure.Persistence.PostgreSql;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Insurance.Infrastructure.Startup;

// Solo Development: aplica migraciones EF, siembra usuario demo, póliza de ejemplo y reglas de precios iniciales en Mongo.
// Las cotizaciones requieren al menos un documento de reglas activo en Mongo (no hay factores de producto hardcodeados en C#).
public sealed class DevelopmentDataSeeder(
    IServiceProvider serviceProvider,
    IHostEnvironment environment,
    ILogger<DevelopmentDataSeeder> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (!environment.IsDevelopment())
            return;

        using var scope = serviceProvider.CreateScope();
        var databaseContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var mongoContext = scope.ServiceProvider.GetRequiredService<MongoContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await databaseContext.Database.MigrateAsync(cancellationToken);
        await SeedPricingRulesAsync(mongoContext, cancellationToken);
        await SeedDemoUserAndPolicyAsync(databaseContext, userManager, cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private async Task SeedDemoUserAndPolicyAsync(
        AppDbContext databaseContext,
        UserManager<ApplicationUser> userManager,
        CancellationToken cancellationToken)
    {
        const string demoEmail = "demo@example.com";
        const string demoPassword = "Password1";

        var demoUser = await userManager.FindByEmailAsync(demoEmail);
        if (demoUser is null)
        {
            demoUser = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = demoEmail,
                Email = demoEmail,
                EmailConfirmed = true
            };
            var createResult = await userManager.CreateAsync(demoUser, demoPassword);
            if (!createResult.Succeeded)
            {
                logger.LogWarning("Demo user creation failed: {Errors}", string.Join(",", createResult.Errors.Select(e => e.Description)));
                return;
            }

            logger.LogInformation("Seeded demo user {Email} / {Password}", demoEmail, demoPassword);
        }

        if (await databaseContext.Policies.AnyAsync(p => p.UserId == demoUser.Id, cancellationToken))
            return;

        var demoPolicy = new Policy
        {
            Id = Guid.NewGuid(),
            UserId = demoUser.Id,
            CoverageLevel = CoverageLevel.Basic,
            Status = PolicyStatus.Active,
            CreatedAt = DateTimeOffset.UtcNow,
            InsuredProperty = new InsuredProperty
            {
                Type = PropertyType.House,
                InsuredValue = 150_000m,
                Address = new Address("Calle 123", "La Plata", "Buenos Aires", "1900", "AR")
            }
        };
        databaseContext.Policies.Add(demoPolicy);
        await databaseContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded demo policy {PolicyId} for {UserId}", demoPolicy.Id, demoUser.Id);
    }

    private static async Task SeedPricingRulesAsync(MongoContext mongoContext, CancellationToken cancellationToken)
    {
        var activeFilter = Builders<PricingRulesDocument>.Filter.Eq(x => x.IsActive, true);
        var activeCount = await mongoContext.PricingRules.CountDocumentsAsync(activeFilter, cancellationToken: cancellationToken);
        if (activeCount > 0)
            return;

        var rulesDocument = new PricingRulesDocument
        {
            Id = ObjectId.GenerateNewId().ToString(),
            Version = 1,
            IsActive = true,
            BaseFactor = 0.002m,
            LocationAdjustments =
            [
                new LocationAdjustmentDoc { Province = "Buenos Aires", Multiplier = 1.2m }
            ],
            PropertyTypeAdjustments =
            [
                new PropertyTypeAdjustmentDoc { Type = "House", Multiplier = 1.1m },
                new PropertyTypeAdjustmentDoc { Type = "Apartment", Multiplier = 0.9m }
            ],
            CoverageLevels =
            [
                new CoverageLevelDoc { Level = "Basic", Multiplier = 1.0m },
                new CoverageLevelDoc { Level = "Premium", Multiplier = 1.5m }
            ]
        };

        await mongoContext.PricingRules.InsertOneAsync(rulesDocument, cancellationToken: cancellationToken);
    }
}
