using GazpromBackendTest.Web.Middlewares;

namespace GazpromBackendTest.Web;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddScoped<GlobalExceptionMiddleware>();
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
        services.AddProblemDetails();
        services.AddAutoMapper(Assembly.GetExecutingAssembly());

        return services;
    }
}
