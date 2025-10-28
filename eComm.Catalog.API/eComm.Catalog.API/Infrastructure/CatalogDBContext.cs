using Microsoft.EntityFrameworkCore;
using eComm.Catalog.API.Domain.Models;
namespace eComm.Catalog.API.Infrastructure
{
    public class CatalogDBContext:DbContext
    {
        public CatalogDBContext(DbContextOptions<CatalogDBContext> options):base(options)
        {
            
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Brand)
                .WithOne(b => b.Product)
                .HasForeignKey<Brand>(b => b.ProductId);

            modelBuilder.Entity<Product>()
                .HasOne(c => c.Category)
                .WithOne(p => p.Product)
                .HasForeignKey<Category>(p => p.ProductId);
        }



    }
}
