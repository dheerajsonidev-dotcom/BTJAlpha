using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace BTJAlpha.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationLayer(this IServiceCollection services)
    {
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        //services.AddMediatR(Assembly.GetExecutingAssembly());// old version of .NET

        // NEW: Correct registration for MediatR v14+
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());

            // If you want to add behaviors in the future, do it here:
            // cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        //services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        return services;
    }

}


