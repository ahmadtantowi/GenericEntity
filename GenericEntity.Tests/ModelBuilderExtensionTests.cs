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

        private static DbContextOptions<TContext> CreateOptions<TContext>()
            where TContext : DbContext
        {
            return new DbContextOptionsBuilder<TContext>()
                .UseSqlite("Data Source=:memory:")
                .Options;
        }
    }
}
