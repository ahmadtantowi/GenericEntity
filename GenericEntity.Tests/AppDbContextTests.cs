using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GenericEntity.Abstractions;
using GenericEntity.Tests.TestInfrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GenericEntity.Tests
{
    public class AppDbContextTests
    {
        [Fact]
        public async Task EntityAndSaveChangesAsync_SupportCrudOperations()
        {
            await using var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            await using var context = await CreateContextAsync(connection);
            var appContext = (IAppDbContext<ITestEntity>)context;

            appContext.Entity<TestEntity>().Add(new TestEntity { Name = "created" });
            Assert.Equal(1, await context.SaveChangesAsync(CancellationToken.None));

            context.ChangeTracker.Clear();
            var entity = await appContext.Entity<TestEntity>().SingleAsync();
            Assert.Equal("created", entity.Name);

            entity.Name = "updated";
            Assert.Equal(1, await context.SaveChangesAsync(CancellationToken.None));

            context.ChangeTracker.Clear();
            Assert.Equal("updated", await appContext.Entity<TestEntity>().Select(x => x.Name).SingleAsync());

            appContext.Entity<TestEntity>().Remove(entity);
            Assert.Equal(1, await context.SaveChangesAsync(CancellationToken.None));

            context.ChangeTracker.Clear();
            Assert.Equal(0, await appContext.Entity<TestEntity>().CountAsync());
        }

        [Fact]
        public async Task BeginTransactionAsync_SupportsRollback()
        {
            await using var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            await using var context = await CreateContextAsync(connection);
            var appContext = (IAppDbContext<ITestEntity>)context;

            await using var transaction = await context.BeginTransactionAsync(CancellationToken.None);
            appContext.Entity<TestEntity>().Add(new TestEntity { Name = "rolled back" });
            await context.SaveChangesAsync(CancellationToken.None);
            await transaction.RollbackAsync();

            context.ChangeTracker.Clear();
            Assert.Equal(0, await appContext.Entity<TestEntity>().CountAsync());
        }

        [Fact]
        public async Task GenericAppDbContext_ExposesRegisteredEntitiesWithoutForwardingMethod()
        {
            await using var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            var options = new DbContextOptionsBuilder<BoilerplateFreeTestDbContext>()
                .UseSqlite(connection)
                .Options;
            await using var context = new BoilerplateFreeTestDbContext(options);
            await context.Database.EnsureCreatedAsync();
            IAppDbContext<ITestEntity> appContext = context;

            appContext.Entity<TestEntity>().Add(new TestEntity { Name = "created" });
            await context.SaveChangesAsync(CancellationToken.None);

            context.ChangeTracker.Clear();
            Assert.Equal("created", await appContext.Entity<TestEntity>().Select(x => x.Name).SingleAsync());
        }

        private static async Task<TestDbContext> CreateContextAsync(SqliteConnection connection)
        {
            var options = new DbContextOptionsBuilder<TestDbContext>()
                .UseSqlite(connection)
                .Options;
            var context = new TestDbContext(options);
            await context.Database.EnsureCreatedAsync();
            return context;
        }
    }
}
