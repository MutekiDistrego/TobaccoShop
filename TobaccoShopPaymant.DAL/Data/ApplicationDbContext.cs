using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using TobaccoShopPaymant.Domain.Entities;

namespace TobaccoShopPaymant.DAL.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<OrderPayment> OrderPayments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Client>().HasQueryFilter(c => !c.IsDeleted);
            modelBuilder.Entity<Order>().HasQueryFilter(o => !o.IsDeleted);
            modelBuilder.Entity<OrderPayment>()
        .HasKey(op => op.OrderId);

            modelBuilder.Entity<Order>()
        .HasOne(o => o.Payment)
        .WithOne(op => op.Order)
        .HasForeignKey<OrderPayment>(op => op.OrderId); 
            modelBuilder.Entity<OrderItem>()
                .HasIndex(oi => oi.OrderId);
        }
    }
}
