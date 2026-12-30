using GenericEntity.Abstractions;
using GenericEntity.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GenericEntity.Tests.TestInfrastructure
{
    public interface ITestEntity : IEntity { }

    public interface IOtherTestEntity : IEntity { }

    public class TestEntity : ITestEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class ConfiguredTestEntity : ITestEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class OtherTestEntity : IOtherTestEntity
    {
        public int Id { get; set; }
    }

    public abstract class TestEntityConfiguration<TEntity> : IEntityTypeConfiguration<TEntity>
        where TEntity : class
    {
        public virtual void Configure(EntityTypeBuilder<TEntity> builder) { }
    }

    public class ConfiguredTestEntityConfiguration : TestEntityConfiguration<ConfiguredTestEntity>
    {
        public override void Configure(EntityTypeBuilder<ConfiguredTestEntity> builder)
        {
            builder.Property(x => x.Name).HasMaxLength(42);
        }
    }

    public class TestDbContext : AppDbContext<TestDbContext>, IAppDbContext<ITestEntity>
    {
        public TestDbContext(DbContextOptions<TestDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyEntityRegistration();
        }

        DbSet<TEntity> IAppDbContext<ITestEntity>.Entity<TEntity>()
        {
            return Set<TEntity>();
        }
    }

    public class OtherTestDbContext : AppDbContext<OtherTestDbContext>, IAppDbContext<IOtherTestEntity>
    {
        public OtherTestDbContext(DbContextOptions<OtherTestDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyEntityRegistration();
        }

        DbSet<TEntity> IAppDbContext<IOtherTestEntity>.Entity<TEntity>()
        {
            return Set<TEntity>();
        }
    }

    public class BoilerplateFreeTestDbContext : AppDbContext<BoilerplateFreeTestDbContext, ITestEntity>
    {
        public BoilerplateFreeTestDbContext(DbContextOptions<BoilerplateFreeTestDbContext> options) : base(options) { }
    }

    public class CustomizedBoilerplateFreeTestDbContext : AppDbContext<CustomizedBoilerplateFreeTestDbContext, ITestEntity>
    {
        public CustomizedBoilerplateFreeTestDbContext(DbContextOptions<CustomizedBoilerplateFreeTestDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<AdditionalTestEntity>();
        }
    }

    public class AdditionalTestEntity
    {
        public int Id { get; set; }
    }
}
