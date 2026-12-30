using GenericEntity.Extensions;
using GenericEntity.Sample.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GenericEntity.Sample.Extensions
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddDatabase(this IServiceCollection services)
        {
            services.AddGenericEntityDbContext<SampleDbContext, ISampleDbContext>(
                options => options.UseSqlite("Data Source=sample.db"));

            return services;
        }
    }
}