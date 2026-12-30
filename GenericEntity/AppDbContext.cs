using System.Threading;
using System.Threading.Tasks;
using GenericEntity.Abstractions;
using GenericEntity.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace GenericEntity
{
    public abstract class AppDbContext<TContext> : DbContext, IAppDbContext where TContext : DbContext
    {
        public DatabaseFacade DbFacade => Database;

        public AppDbContext() : base() {}
        public AppDbContext(DbContextOptions<TContext> options) : base(options) { }

        public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken)
        {
            return Database.BeginTransactionAsync(cancellationToken);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return base.SaveChangesAsync(cancellationToken);
        }

        protected abstract override void OnModelCreating(ModelBuilder modelBuilder);
    }

    public abstract class AppDbContext<TContext, TEntity> : AppDbContext<TContext>, IAppDbContext<TEntity>
        where TContext : DbContext
        where TEntity : class, IEntity
    {
        public AppDbContext() : base() { }
        public AppDbContext(DbContextOptions<TContext> options) : base(options) { }

        public DbSet<UEntity> Entity<UEntity>() where UEntity : class, TEntity
        {
            return Set<UEntity>();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyEntityRegistration<TEntity>(typeof(TEntity).Assembly, typeof(TContext).Assembly);
        }
    }
}