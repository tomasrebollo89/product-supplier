using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ProductSupplier.Domain.Models;
using ProductSupplier.Domain.Persistence;
using ProductSupplier.Infrastructure.Persistence;


namespace ProductSupplier.Infrastructure
{
    public static class DependencyInjection
    {
        public static void AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddScoped<IProductsRepository, ProductsRepository>();

            // Register the dictionary for the in memory database
            services.AddSingleton(provider => 
            {
                var productsDataLoader = new ProductsDataLoader();
                var appLifetime = provider.GetRequiredService<IHostApplicationLifetime>();
                var logger = provider.GetRequiredService<ILogger<IServiceCollection>>();
                
                // Get the token that is triggered when the application starts to shutdown.
                var cancellationToken = appLifetime.ApplicationStopping;

                try
                {
                    // Execute asynchronous load and wait for the result.
                    // If the host shuts down, the token activates and throws OperationCanceledException.
                    return productsDataLoader
                            .LoadDataAsync(cancellationToken)
                            .GetAwaiter()
                            .GetResult();
                }
                catch (OperationCanceledException)
                {
                    logger.LogInformation("Data loading canceled while application was shutting down.");
                    return new Dictionary<long, Product>(); // Return empty dictionary
                }
            });
        }
    }
}