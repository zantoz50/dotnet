using LearnDotNet.Application.Interfaces;
using LearnDotNet.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace LearnDotNet.Infrastructure.Persistence
{
    public class LearnDbContext : DbContext, ILearnDbContext
    {
        public LearnDbContext(DbContextOptions<LearnDbContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var result = await base.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}

