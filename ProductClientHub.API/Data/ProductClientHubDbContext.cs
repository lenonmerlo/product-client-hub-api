using Microsoft.EntityFrameworkCore;
using ProductClientHub.API.Data.Configurations;
using ProductClientHub.API.Models;

namespace ProductClientHub.API.Data
{
    public class ProductClientHubDbContext : DbContext
    {
        public ProductClientHubDbContext(DbContextOptions<ProductClientHubDbContext> options)
            : base(options)
        {
        }

        public DbSet<Client> Clients { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new ClientConfiguration());

            base.OnModelCreating(modelBuilder);
        }
    }
}