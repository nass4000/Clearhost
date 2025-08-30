using Microsoft.EntityFrameworkCore;
using WordpressHostingService.Core.Entities;

namespace WordpressHostingService.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<WordpressInstance> WordpressInstances { get; set; }
        public DbSet<HostingPlan> HostingPlans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<WordpressInstance>().ToTable("WordpressInstances");
            modelBuilder.Entity<HostingPlan>().ToTable("HostingPlans");
        }
    }
}