using Microsoft.EntityFrameworkCore;
using BlazorServerApp.Domain.Entities;
namespace BlazorServerApp.Infrastructure.Persistence
{

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<UserProfile> UserProfiles => Set<UserProfile>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().ToTable("Product").HasKey(x => x.Id);
            modelBuilder.Entity<UserProfile>().ToTable("UserProfile").HasKey(x => x.Id);
        }
    }

}
