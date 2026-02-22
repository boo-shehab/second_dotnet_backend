using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using MediatR;

namespace TaskManager.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Get the assembly that contains the MediatR handlers (which is the current assembly)
            var assembly = Assembly.GetExecutingAssembly();

            // Register all MediatR handlers from the assembly. This will automatically find all classes that implement IRequestHandler<T> and register them with the dependency injection container.
            services.AddMediatR(cfg => 
            {
                cfg.RegisterServicesFromAssembly(assembly);
            });

            return services;
        }
    }
}