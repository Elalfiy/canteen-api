using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Canteen.Models.Data
{
    public class ApplicationDbcontext : DbContext
    {
        public ApplicationDbcontext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Wallet > Wallets { get; set; } 
        public DbSet<MenuItems > MenuItems { get; set; }
        public DbSet <Order > OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);



       
            modelBuilder.Entity<MenuItems>().HasData(
                new MenuItems { Id = 1, Name = "Burger", Price = 50, IsAvailable = true },
                new MenuItems { Id = 2, Name = "Pizza", Price = 80, IsAvailable = true },
                new MenuItems { Id = 3, Name = "Pasta", Price = 60, IsAvailable = true }
            );

     
            modelBuilder.Entity<Customer>().HasData(
                new Customer { Id = 1, FullName = "Ahmed Ali", Role = "Student", Class = 3, Email = "ahmed@student.com", Phone = "01098565437" },
                new Customer { Id = 2, FullName = "Sara Hassan", Role = "Student", Class = 2, Email = "sara@student.com", Phone = "0159765434" }
            );

          
            modelBuilder.Entity<Wallet>().HasData(
                new Wallet { Id = 1, Balance = 200, IsActive = true, LastTopUp = new DateTime(2023, 12, 20), CustomerId = 1 },
                new Wallet { Id = 2, Balance = 100, IsActive = true, LastTopUp = new DateTime(2024, 10, 23), CustomerId = 2 }
            );

  
            modelBuilder.Entity<Order>().HasData(
                new Order { Id = 1, OrderDate = new DateTime(2025, 12, 20), Status = "Completed", TotalAmount = 80, CustomerId = 1 },
                new Order { Id = 2, OrderDate = new DateTime(2026, 10, 23), Status = "Pending", TotalAmount = 50, CustomerId = 2 }
            );

            
            modelBuilder.Entity<Order>()
                .HasMany(o => o.MenuItems)
                .WithMany(m => m.Orders)
                .UsingEntity(j => j.HasData(
                    new { MenuItemsId = 2, OrdersId = 1 }, 
                    new { MenuItemsId = 1, OrdersId = 2 }  
                ));



        }
    }
}
