using System.Reflection;
using FirstExamSimulation.Configurations;
using FirstExamSimulation.Models;
using Microsoft.EntityFrameworkCore;

namespace FirstExamSimulation.Contexts
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.ApplyConfiguration<ProductConfiguration>
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);
        }

        public DbSet <Product> Products { get; set; }

        public DbSet <Category> Categories { get; set; }
  
    }
}
