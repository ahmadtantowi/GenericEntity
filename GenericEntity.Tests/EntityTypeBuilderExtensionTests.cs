using System.Linq;
using GenericEntity.Extensions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GenericEntity.Tests
{
    public class EntityTypeBuilderExtensionTests
    {
        [Fact]
        public void AllPropertyInfo_ExcludesVirtualProperties()
        {
            var builder = new ModelBuilder().Entity<PropertyEntity>();

            var properties = builder.AllPropertyInfo()
                .Select(x => x.Name)
                .OrderBy(x => x)
                .ToArray();

            Assert.Equal(new[] { nameof(PropertyEntity.Id), nameof(PropertyEntity.Name) }, properties);
        }

        [Fact]
        public void AllPropertyBuilder_AppliesPropertyFilter()
        {
            var builder = new ModelBuilder().Entity<PropertyEntity>();

            var property = builder.AllPropertyBuilder(x => x.Name == nameof(PropertyEntity.Name)).Single();

            Assert.Equal(nameof(PropertyEntity.Name), property.Metadata.Name);
        }

        private class PropertyEntity
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public virtual string VirtualName { get; set; }
        }
    }
}
