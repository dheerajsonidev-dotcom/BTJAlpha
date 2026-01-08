using BTJAlpha.Application.Interfaces.Common;
using BTJAlpha.Domain.Entities.Identity;
using BTJAlpha.Persistance.Contexts;
using BTJAlpha.Persistance.Seeder;
using BTJAlpha.Persistence.Extensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BTJAlpha.Persistance.Extensions;

public static class PersistenceServiceRegistration
{
    public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default");

        // 1. Configure EF Core with SQL Server
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlServer(connectionString, sqlOptions =>
            {
                // Resilience: Retry on transient failures
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(10),
                    errorNumbersToAdd: null
                );
            });
        });

        // 2. Register the Seeder (As a concrete class)
        services.AddScoped<IDatabaseSeeder, DatabaseSeeder>();

        // 3. Configure Identity
        services.AddIdentity<ApplicationUser, Role>(options =>
        {
            // Password Policy
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 8;

            // User Policy
            options.User.RequireUniqueEmail = true;

            // SignIn Policy
            // Set to 'false' initially to allow testing without Email Service
            options.SignIn.RequireConfirmedEmail = false;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        // 4. Token Configuration (for Reset Password links)
        services.Configure<DataProtectionTokenProviderOptions>(opt =>
                opt.TokenLifespan = TimeSpan.FromHours(2));

        services.AddRepositories();
        //services.Configure<EmailSettings>(configuration.GetSection(key: "EmailSettings"));
        return services;
    }

}
