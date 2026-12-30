using System;
using GenericEntity.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GenericEntity.Extensions
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddGenericEntityDbContext<TContext, TContract>(
            this IServiceCollection services,
            Action<DbContextOptionsBuilder> optionsAction = null,
            ServiceLifetime contextLifetime = ServiceLifetime.Scoped,
            ServiceLifetime optionsLifetime = ServiceLifetime.Scoped)
            where TContext : DbContext, TContract
            where TContract : class, IAppDbContext
        {
            services.AddDbContext<TContext>(optionsAction, contextLifetime, optionsLifetime);
            services.Add(new ServiceDescriptor(
                typeof(TContract),
                serviceProvider => serviceProvider.GetRequiredService<TContext>(),
                contextLifetime));

            return services;
        }
    }
}
