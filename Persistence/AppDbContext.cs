using Microsoft.EntityFrameworkCore;
using SenswiseCase1.Domain;

namespace SenswiseCase1.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(x => x.Ad).IsRequired();
                entity.Property(x => x.Soyad).IsRequired();
                entity.Property(x => x.Email).IsRequired();
            });
        }
    }
}
