using Insurance.Application.Interfaces;
using Insurance.Infrastructure.Configuration;
using Insurance.Infrastructure.Identity;
using Insurance.Infrastructure.Persistence.Mongo;
using Insurance.Infrastructure.Persistence.PostgreSql;
using Insurance.Infrastructure.Repositories;
using Insurance.Infrastructure.Services;
using Insurance.Infrastructure.Startup;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Insurance.Infrastructure;

// Registra EF Core (PostgreSQL), Identity, MongoDB, repositorios, JWT y el seeder solo en Development.
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.Configure<MongoSettings>(configuration.GetSection(MongoSettings.SectionName));

        var pg = configuration.GetConnectionString("PostgreSql")
            ?? throw new InvalidOperationException("ConnectionStrings:PostgreSql is not configured.");

        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(pg));

        services
            .AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        services.AddSingleton<MongoContext>();
        services.AddScoped<IPricingRulesRepository, PricingRulesRepository>();
        services.AddScoped<IQuoteRepository, QuoteRepository>();
        services.AddScoped<IPolicyRepository, PolicyRepository>();
        services.AddScoped<IClaimRepository, ClaimRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddSingleton<IJwtService, JwtService>();

        if (environment.IsDevelopment())
            services.AddHostedService<DevelopmentDataSeeder>();

        return services;
    }
}
