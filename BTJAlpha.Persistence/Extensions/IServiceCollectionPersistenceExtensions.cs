using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Persistance.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace BTJAlpha.Persistence.Extensions;
public static class IServiceCollectionPersistenceExtensions
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        return services
            .AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>))
            .AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork));
    }
}
