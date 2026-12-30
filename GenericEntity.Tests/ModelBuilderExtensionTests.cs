using GenericEntity.Extensions;
using GenericEntity.Tests.ExternalEntities;
using GenericEntity.Tests.TestInfrastructure;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GenericEntity.Tests
{
    public class ModelBuilderExtensionTests
    {
        [Fact]
        public void ApplyEntityRegistration_RegistersMarkedEntitiesAndCustomConfiguration()
        {
            using var context = new TestDbContext(CreateOptions<TestDbContext>());

            var model = context.Model;
            var configuredEntity = model.FindEntityType(typeof(ConfiguredTestEntity));

            Assert.NotNull(model.FindEntityType(typeof(TestEntity)));
            Assert.NotNull(configuredEntity);
            Assert.Equal(42, configuredEntity.FindProperty(nameof(ConfiguredTestEntity.Name)).GetMaxLength());
            Assert.Null(model.FindEntityType(typeof(OtherTestEntity)));
        }

        [Fact]
        public void ApplyEntityRegistration_IsolatesEntitiesByContextMarker()
        {
            using var context = new OtherTestDbContext(CreateOptions<OtherTestDbContext>());

            var model = context.Model;

            Assert.NotNull(model.FindEntityType(typeof(OtherTestEntity)));
            Assert.Null(model.FindEntityType(typeof(TestEntity)));
            Assert.Null(model.FindEntityType(typeof(ConfiguredTestEntity)));
        }

        [Fact]
        public void ApplyEntityRegistration_GenericOverloadUsesMarkerAndCallingAssembliesByDefault()
        {
            var builder = new ModelBuilder();

            builder.ApplyEntityRegistration<ITestEntity>();

            var configuredEntity = builder.Model.FindEntityType(typeof(ConfiguredTestEntity));
            Assert.NotNull(builder.Model.FindEntityType(typeof(TestEntity)));
            Assert.NotNull(configuredEntity);
            Assert.Equal(42, configuredEntity.FindProperty(nameof(ConfiguredTestEntity.Name)).GetMaxLength());
            Assert.Null(builder.Model.FindEntityType(typeof(OtherTestEntity)));
        }

        [Fact]
        public void ApplyEntityRegistration_ScansEntitiesAndConfigurationsAcrossAssemblies()
        {
            var builder = new ModelBuilder();

            builder.ApplyEntityRegistration<IMultiAssemblyTestEntity>(
                typeof(LocalMultiAssemblyTestEntity).Assembly,
                typeof(ExternalTestEntity).Assembly);

            var configuredEntity = builder.Model.FindEntityType(typeof(ExternalTestEntity));
            Assert.NotNull(builder.Model.FindEntityType(typeof(LocalMultiAssemblyTestEntity)));
            Assert.NotNull(configuredEntity);
            Assert.Equal(73, configuredEntity.FindProperty(nameof(ExternalTestEntity.Name)).GetMaxLength());
            Assert.NotNull(builder.Model.FindEntityType(typeof(UnconfiguredExternalTestEntity)));
            Assert.Null(builder.Model.FindEntityType(typeof(TestEntity)));
        }

        [Fact]
        public void GenericAppDbContext_RegistersEntitiesAndCustomConfigurationWithoutOverrides()
        {
            using var context = new BoilerplateFreeTestDbContext(CreateOptions<BoilerplateFreeTestDbContext>());

            var model = context.Model;
            var configuredEntity = model.FindEntityType(typeof(ConfiguredTestEntity));

            Assert.NotNull(model.FindEntityType(typeof(TestEntity)));
            Assert.NotNull(configuredEntity);
            Assert.Equal(42, configuredEntity.FindProperty(nameof(ConfiguredTestEntity.Name)).GetMaxLength());
            Assert.Null(model.FindEntityType(typeof(OtherTestEntity)));
        }

        [Fact]
        public void GenericAppDbContext_AllowsAdditionalModelCustomization()
        {
            using var context = new CustomizedBoilerplateFreeTestDbContext(CreateOptions<CustomizedBoilerplateFreeTestDbContext>());

            Assert.NotNull(context.Model.FindEntityType(typeof(TestEntity)));
            Assert.NotNull(context.Model.FindEntityType(typeof(AdditionalTestEntity)));
        }

        private static DbContextOptions<TContext> CreateOptions<TContext>()
            where TContext : DbContext
        {
            return new DbContextOptionsBuilder<TContext>()
                .UseSqlite("Data Source=:memory:")
                .Options;
        }
    }
}
