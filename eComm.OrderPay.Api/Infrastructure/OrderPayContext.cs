using eComm.OrderPay.Api.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace eComm.OrderPay.Api.Infrastructure
{
    public class OrderPayContext:DbContext
    {
        public OrderPayContext(DbContextOptions<OrderPayContext> options):base(options)
        {
 
        }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Order>()
                .HasMany(o => o.OrderItems)
                .WithOne() 
                .HasForeignKey(oi => oi.OrderId); 
        }
    }
}
