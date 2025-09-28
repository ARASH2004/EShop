using Domain.OrderAgg;
using Domain.ProductAgg;
using Domain.SellerAgg;
using Domain.UserAgg;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrustrocture.PersistantEf
{
    public class Context:DbContext
    {
      public DbSet<Order> Orders { get; set; }
      public DbSet<OrderItems> Items { get; set; }
      public DbSet<OrderAddress> OrderAddress { get; set; }
      public DbSet<Product> Products { get; set; }
      public DbSet<Seller> Sellers { get; set; }
      public DbSet<SellerInventory> Inventory { get; set; }
      public DbSet<User> Users { get; set; }
      public DbSet<UserAddress> UserAddresses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(Context).Assembly);
        }
    }
}
