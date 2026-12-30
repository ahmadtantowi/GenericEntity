using GenericEntity.Sample.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace GenericEntity.Sample
{
    public class SampleDbContext : AppDbContext<SampleDbContext, ISampleEntity>, ISampleDbContext
    {
        public SampleDbContext() : base() { }
        public SampleDbContext(DbContextOptions<SampleDbContext> options) : base(options) { }
    }
}