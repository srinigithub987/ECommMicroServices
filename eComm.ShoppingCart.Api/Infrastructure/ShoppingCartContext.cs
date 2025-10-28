using Microsoft.EntityFrameworkCore;
using eComm.ShoppingCart.Api.Domain.Models;
namespace eComm.ShoppingCart.Api.Infrastructure
{
    public class ShoppingCartContext:DbContext
    {
        public ShoppingCartContext(DbContextOptions<ShoppingCartContext> options):base(options)
        {
            
        }

        public DbSet<Cart> ShoppingCarts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Cart>()
                .HasMany(c => c.CartItems)
                .WithOne()
                .HasForeignKey(ci => ci.CartId);
        }
    }
}
