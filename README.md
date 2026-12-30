# Generic Entity
A library to manage EF Core entity easier without adding `DbSet<T>` of every single entity into database context

[![NuGet](https://img.shields.io/nuget/v/GenericEntity.svg?label=NuGet)](https://www.nuget.org/packages/GenericEntity)

See [CHANGELOG.md](CHANGELOG.md) for release history.

## Requirements
- .NET 10
- EF Core 10

## Features
- No need to write each entity field on DbContext
- Support multiple database
- Cleaner query invoke
- Multi-assembly entity and configuration discovery
- Dependency injection registration helper

## Setup
First, create interface that represent entity of database, then implement `IEntity`<br>
```csharp
public interface ISampleEntity : IEntity { }
```
Second, create interface that represent db context that implement `IAppDbContext<TEntity>`, where T is interface of entity that created before
```csharp
public interface ISampleDbContext : IAppDbContext<ISampleEntity> { }
``` 
Third, create entity class that impelement interface entity above
```csharp
public class Blog : ISampleEntity
{
    public string Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
}
```
Forth, create db context class that inherit from `AppDbContext<TContext, TEntity>` and implement interface db context that created before, where `TContext` is db context itself and `TEntity` is interface of entity
```csharp
public class SampleDbContext : AppDbContext<SampleDbContext, ISampleEntity>, ISampleDbContext
{
    public SampleDbContext() : base() { }
    public SampleDbContext(DbContextOptions<SampleDbContext> options) : base(options) { }
}
```
The base context automatically registers entity classes and their custom configurations, and implements `Entity<TEntity>()`.

For additional model customization, override `OnModelCreating` and call the base implementation:
```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    // Additional model configuration
}
```

### Multiple assemblies
By default, entity registration scans the entity marker and db context assemblies. Pass additional assemblies to the generic registration method when entities or configurations are split across projects:
```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.ApplyEntityRegistration<ISampleEntity>(
        typeof(ISampleEntity).Assembly,
        typeof(SampleDbContext).Assembly,
        typeof(ExternalEntity).Assembly);
}
```
Each supplied assembly is scanned for both marked entities and `IEntityTypeConfiguration<T>` implementations. The explicit assembly list replaces the default registration, so do not call `base.OnModelCreating` in this override.

Lastly (optional), register the db context and its contract into the service container
```csharp
services.AddGenericEntityDbContext<SampleDbContext, ISampleDbContext>(
    options => options.UseSqlite("Data Source=sample.db"));
```
Both registrations resolve the same context instance within a scope. Optional `contextLifetime` and `optionsLifetime` parameters match EF Core's `AddDbContext` defaults.

## Usage
Instead of inject db context instance (when using DI), you can inject interface db context (second step) into constructor
```csharp
public class BlogController : Controller
{
    private readonly ISampleDbContext _dbContext;

    public BlogController(ISampleDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    ...
}
```
And then invoke method `Entity<TEntity>` when query to some entity
```csharp
public class BlogController : Controller
{
    ...

    [HttpGet("{id}")]
    public async Task<IActionResult> ReadDetail(string id, CancellationToken ct)
    {
        var blog = await _dbContext.Entity<Blog>()
            .Where(x => x.Id == id)
            .FirstOrDefaultAsync(ct);

        return new OkObjectResult(blog);
    }
}
```
