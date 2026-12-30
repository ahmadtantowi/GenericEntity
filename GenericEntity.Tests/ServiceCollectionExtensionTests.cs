using GenericEntity.Abstractions;
using GenericEntity.Extensions;
using GenericEntity.Tests.TestInfrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GenericEntity.Tests
{
    public class ServiceCollectionExtensionTests
    {
        [Fact]
        public void AddGenericEntityDbContext_ResolvesSameScopedContextThroughContract()
        {
            var services = new ServiceCollection();

            var result = services.AddGenericEntityDbContext<BoilerplateFreeTestDbContext, IAppDbContext<ITestEntity>>(
                options => options.UseSqlite("Data Source=:memory:"));
            using var provider = services.BuildServiceProvider();
            using var firstScope = provider.CreateScope();
            using var secondScope = provider.CreateScope();

            var context = firstScope.ServiceProvider.GetRequiredService<BoilerplateFreeTestDbContext>();
            var contract = firstScope.ServiceProvider.GetRequiredService<IAppDbContext<ITestEntity>>();
            var contextFromSecondScope = secondScope.ServiceProvider.GetRequiredService<BoilerplateFreeTestDbContext>();

            Assert.Same(services, result);
            Assert.Same(context, contract);
            Assert.NotSame(context, contextFromSecondScope);
            Assert.Equal("Microsoft.EntityFrameworkCore.Sqlite", context.Database.ProviderName);
        }

        [Fact]
        public void AddGenericEntityDbContext_ForwardsContextLifetime()
        {
            var services = new ServiceCollection();
            services.AddGenericEntityDbContext<BoilerplateFreeTestDbContext, IAppDbContext<ITestEntity>>(
                options => options.UseSqlite("Data Source=:memory:"),
                contextLifetime: ServiceLifetime.Transient,
                optionsLifetime: ServiceLifetime.Singleton);
            using var provider = services.BuildServiceProvider();

            var first = provider.GetRequiredService<IAppDbContext<ITestEntity>>();
            var second = provider.GetRequiredService<IAppDbContext<ITestEntity>>();

            Assert.NotSame(first, second);
        }
    }
}
