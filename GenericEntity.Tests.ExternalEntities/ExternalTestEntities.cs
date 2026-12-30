using GenericEntity.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GenericEntity.Tests.ExternalEntities
{
    public interface IMultiAssemblyTestEntity : IEntity { }

    public class ExternalTestEntity : IMultiAssemblyTestEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class ExternalTestEntityConfiguration : IEntityTypeConfiguration<ExternalTestEntity>
    {
        public void Configure(EntityTypeBuilder<ExternalTestEntity> builder)
        {
            builder.Property(x => x.Name).HasMaxLength(73);
        }
    }

    public class UnconfiguredExternalTestEntity : IMultiAssemblyTestEntity
    {
        public int Id { get; set; }
    }
}
