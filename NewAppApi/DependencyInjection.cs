using NewApp.Application;
using NewApp.Infrastructure;

namespace NewAppApi
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAppDI(this IServiceCollection services)
        {
            services.AddApplicationDI();
            services.AddInfrastructureDI();
            return services;
        }
    }
}
