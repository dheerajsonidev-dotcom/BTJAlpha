using Zenvy.Application.Interfaces.Identity;
using Zenvy.Infrastructure.Services.Identity;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Zenvy.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddLocalization(options =>
            {
                options.ResourcesPath = "Resources";
            });

            services.AddTransient<IAuthService, AuthService>();
            //services.AddTransient<IUserService, UserService>();
            //services.AddTransient<IRolePermissionService, RolePermissionService>();
            //services.AddTransient<ITokenService, IdentityService>();
            //services.AddTransient<IRoleService, RoleService>();
            //services.AddTransient<IAccountService, AccountService>();
            //services.AddSingleton<IEmailSender, EmailSender>();
            //services.AddTransient<IEmailPopulateBody, EmailPopulateBody>();
            //services.AddTransient<INotificationService, NotificationService>();
            //services.AddTransient<ICsvExportService, CsvExportService>();

            //services.AddScoped<IRequiredFieldService, RequiredFieldService>();
            //services.AddScoped<IUploadService, UploadService>();
            //services.AddScoped<IPermissionService, PermissionService>();
            //services.AddScoped<IBulkUploadService, BulkUploadService>();          
            //services.AddScoped<IDuplicateRecordsForBulkService, DuplicateRecordsForBulkService>();          

            return services;
        }
    }
}
