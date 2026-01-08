using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using BTJAlpha.Application.Interfaces.Common;
using BTJAlpha.Domain.Entities.Identity;
using BTJAlpha.Persistance.Contexts;
using BTJAlpha.Shared.Constants.Common;
using static BTJAlpha.Shared.Constants.Common.ApplicationConstants;

namespace BTJAlpha.Persistance.Seeder
{
    public class DatabaseSeeder : IDatabaseSeeder
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<Role> _roleManager;
        private readonly IStringLocalizer<DatabaseSeeder> _localizer;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<DatabaseSeeder> _logger;
        public DatabaseSeeder(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<Role> roleManager, ILogger<DatabaseSeeder> logger, IStringLocalizer<DatabaseSeeder> localizer, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
            _localizer = localizer;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task Initialize()
        {
            await SeedRolesAsync();
            await SeedAdminUserAsync();
            //await SeedRolesAndAdminUserAsync();
        }

        private async Task SeedRolesAsync()
        {
            // Define all roles you need here
            var roles = new[] { RoleConstant.Administrator, RoleConstant.User ,RoleConstant.Manager};

            foreach (var roleName in roles)
            {
                // Check if Role Exists
                if (!await _roleManager.RoleExistsAsync(roleName))
                {
                    var role = new Role
                    {
                        Name = roleName,
                        NormalizedName = roleName.ToUpper(),
                        Description = roleName == RoleConstant.Administrator
                            ? RoleConstant.AdminDescription
                            : roleName == RoleConstant.Manager ? RoleConstant.ManagerDescription : RoleConstant.UserDescription
                    };

                    // Use RoleManager to create
                    await _roleManager.CreateAsync(role);
                    _logger.LogInformation($"Seeded Role: {roleName}");
                }
            }
        }

        private async Task SeedAdminUserAsync()
        {
            var adminEmail = "admin@btjalphatechnology.com";

            // Check if Admin exists
            var adminUser = await _userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    Id = Guid.NewGuid(), // Good practice to set explicit ID or let DB handle it
                    FullName = "System Admin",
                    Email = adminEmail,
                    UserName = adminEmail,
                    EmailConfirmed = true,
                    IsActive = true
                };

                // Create User
                var result = await _userManager.CreateAsync(adminUser, ApplicationConstants.DefaultPassword);

                if (result.Succeeded)
                {
                    _logger.LogInformation("Seeded Default Admin User.");

                    // Assign Role
                    await _userManager.AddToRoleAsync(adminUser, RoleConstant.Administrator);
                    _logger.LogInformation("Assigned Admin Role to Default User.");
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        _logger.LogError($"Error creating admin: {error.Description}");
                    }
                }
            }
        }
        private async Task SeedRolesAndAdminUserAsync()
        {
            var existingRolesCount = await _context.Roles.CountAsync();
            if (existingRolesCount == 0)
            {
                var roles = new List<Role>
                {
                    new Role
                    {
                        Id = Guid.NewGuid(),
                        Name = RoleConstant.Administrator,
                        NormalizedName = RoleConstant.Administrator.ToUpperInvariant(),
                        Description = RoleConstant.AdminDescription
                    },
                    new Role
                    {
                        Id = Guid.NewGuid(),
                        Name = RoleConstant.User,
                        NormalizedName = RoleConstant.User.ToUpperInvariant(),
                        Description = RoleConstant.UserDescription
                    }
                };

                await _context.Roles.AddRangeAsync(roles, CancellationToken.None);
                await _context.SaveChangesAsync(CancellationToken.None);

                await SeedDefaultAdminAsync();
            }
        }

        private async Task SeedDefaultAdminAsync()
        {
            var adminEmail = "admin@autocaredxb.com";
            var adminExists = await _userManager.FindByEmailAsync(adminEmail);

            // Ensure the Administrator role exists
            var adminRoleInDb = await _roleManager.FindByNameAsync(RoleConstant.Administrator);
            if (adminRoleInDb == null)
            {
                var adminRole = new Role
                {
                    Id = Guid.NewGuid(),
                    Name = RoleConstant.Administrator,
                    NormalizedName = RoleConstant.Administrator.ToUpperInvariant(),
                    Description = RoleConstant.AdminDescription
                };

                await _roleManager.CreateAsync(adminRole);
            }

            // Create admin user if missing
            if (adminExists == null)
            {
                var admin = new ApplicationUser
                {
                    FullName = "Admin",
                    Email = adminEmail,
                    UserName = adminEmail,
                    EmailConfirmed = true,
                    RefreshToken = string.Empty,
                    ProfilePictureDataUrl = string.Empty,
                    IsActive = true
                };

                var createResult = await _userManager.CreateAsync(admin, ApplicationConstants.DefaultPassword);

                if (!createResult.Succeeded)
                {
                    foreach (var error in createResult.Errors)
                        _logger.LogError($"Error creating admin user: {error.Description}");
                    return;
                }

                adminExists = admin; // Update reference to the newly created admin
                _logger.LogInformation("Default admin user created successfully.");
            }

            // Assign admin to Administrator role if not already assigned
            var roles = await _userManager.GetRolesAsync(adminExists);
            if (!roles.Contains(RoleConstant.Administrator))
            {
                var result = await _userManager.AddToRoleAsync(adminExists, RoleConstant.Administrator);
                if (result.Succeeded)
                    _logger.LogInformation("Admin user assigned to Administrator role.");
                else
                    foreach (var error in result.Errors)
                        _logger.LogError($"Error assigning role: {error.Description}");
            }
        }
    }
}
