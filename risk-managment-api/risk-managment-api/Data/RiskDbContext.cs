using Microsoft.EntityFrameworkCore;
using risk_managment_api.Models;

namespace risk_managment_api.Data
{
    public class RiskDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Role> Roles { get; set; }

        public RiskDbContext(DbContextOptions<RiskDbContext> options) : base(options)
        {
        }

        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().ToTable("users");
            modelBuilder.Entity<Company>().ToTable("companies");

            modelBuilder.Entity<Company>()
                .HasMany<User>()
                .WithOne(u => u.Company)
                .HasForeignKey(u => u.CurrentContextId)
                .IsRequired(false);
        }
    }
}
