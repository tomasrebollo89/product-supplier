using Microsoft.Extensions.DependencyInjection;
using ProductSupplier.Application.Services;

namespace ProductSupplier.Application
{
    public static class DependencyInjection
    {
        public static void AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IProductsService, ProductsService>();
        }
    }
}