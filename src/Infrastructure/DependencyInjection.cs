using GazpromBackendTest.Application.Common.Interfaces;
using GazpromBackendTest.Application.Persistence;
using GazpromBackendTest.Infrastructure.Common.Persistence;
using GazpromBackendTest.Infrastructure.Persistence.Repositories;
using GazpromBackendTest.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GazpromBackendTest.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddHttpContextAccessor()
            .AddServices()
            .AddPersistence(configuration);

        return services;
    }
    
    private static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddScoped<IOfferRepository, OfferRepository>();
        services.AddScoped<ISupplierRepository, SupplierRepository>();
        
        return services;
    }

    private static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<GazpromDbContext>(options
            => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        return services;
    }
    
}