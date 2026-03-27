using AppRazor.src.Repositories;
using AppRazor.src.Repositories.Interface;
using AppRazor.src.Services;
using AppRazor.src.Services.Interfaces;
namespace AppRazor.src
{
    public static class DependencyInyection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {

            //Repositories
            services.AddScoped<ICuentaRepository, CuentaRepository>();

            //services
            services.AddScoped<ICuentaService, CuentaService>();

            return services;
        }
    }
}
