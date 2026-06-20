using System;
using MenuSphere.Domain;
using Microsoft.EntityFrameworkCore;


namespace MenuSphere.Infrastructure
{
    public class MenuSphereDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source = (localdb)\\MSSQLLocalDB;Initial Catalog = MenuSpere.db");
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Table> Tables { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<Category> Categories { get; set; }



        public static void CreateInitialDatabase(MenuSphereDbContext context)
        {
            context.Database.EnsureDeleted();
            context.Database.Migrate();

            // Seed Categories
            var appetizerCategory = new Category { Id = Guid.NewGuid(), Name = "Appetizers" };
            var mainCourseCategory = new Category { Id = Guid.NewGuid(), Name = "Main Courses" };
            var dessertCategory = new Category { Id = Guid.NewGuid(), Name = "Desserts" };
            var beverageCategory = new Category { Id = Guid.NewGuid(), Name = "Beverages" };

            context.Categories.AddRange(appetizerCategory, mainCourseCategory, dessertCategory, beverageCategory);

            // Seed Users
            context.Users.AddRange(
                new User
                {
                    Id = Guid.NewGuid(),
                    FullName = "Admin User",
                    Email = "admin@menusphere.com",
                    PasswordHash = "admin", 
                    Role = "Admin"
                },
                new User
                {
                    Id = Guid.NewGuid(),
                    FullName = "Cashier User",
                    Email = "cashier@menusphere.com",
                    PasswordHash = "cashier",
                    Role = "cashier"
                }
            );

          
            context.Tables.AddRange(
                new Table { Id = Guid.NewGuid(), TableNumber = 1, Capacity = 4, IsOccupied = false },
                new Table { Id = Guid.NewGuid(), TableNumber = 2, Capacity = 2, IsOccupied = false },
                new Table { Id = Guid.NewGuid(), TableNumber = 3, Capacity = 6, IsOccupied = false },
                new Table { Id = Guid.NewGuid(), TableNumber = 4, Capacity = 4, IsOccupied = false }
            );

           
            context.MenuItems.AddRange(
                new MenuItem { Id = Guid.NewGuid(), Name = "Spring Rolls", Description = "Crispy fried spring rolls.", Price = 5.99m, ImageUrl = "/images/springrolls.jpg", IsAvailable = true, CategoryId = appetizerCategory.Id },
                new MenuItem { Id = Guid.NewGuid(), Name = "Grilled Salmon", Description = "Salmon grilled to perfection.", Price = 15.99m, ImageUrl = "/images/salmon.jpg", IsAvailable = true, CategoryId = mainCourseCategory.Id },
                new MenuItem { Id = Guid.NewGuid(), Name = "Chocolate Cake", Description = "Rich and decadent chocolate cake.", Price = 6.50m, ImageUrl = "/images/cake.jpg", IsAvailable = true, CategoryId = dessertCategory.Id },
                new MenuItem { Id = Guid.NewGuid(), Name = "Iced Tea", Description = "Freshly brewed iced tea.", Price = 2.50m, ImageUrl = "/images/icedtea.jpg", IsAvailable = true, CategoryId = beverageCategory.Id }
            );
            context.SaveChanges();

            var table1 = context.Tables.First(t => t.TableNumber == 1);
            var cashier = context.Users.First(u => u.Role == "cashier");
            var springRolls = context.MenuItems.First(m => m.Name == "Spring Rolls");
            var grilledSalmon = context.MenuItems.First(m => m.Name == "Grilled Salmon");

            var order1 = new Order
            {
                Id = Guid.NewGuid(),
                CreatedAt = DateTime.UtcNow,
                Status = "Pending",
                TableId = table1.Id,
                UserId = cashier.Id,
                TotalPrice = 0
            };

            context.Orders.Add(order1);
            context.SaveChanges();

            var orderItem1 = new OrderItem
            {
                Id = Guid.NewGuid(),
                Quantity = 2,
                Price = springRolls.Price,
                OrderId = order1.Id,
                MenuItemId = springRolls.Id
            };

            var orderItem2 = new OrderItem
            {
                Id = Guid.NewGuid(),
                Quantity = 1,
                Price = grilledSalmon.Price,
                OrderId = order1.Id,
                MenuItemId = grilledSalmon.Id
            };

            context.OrderItems.AddRange(orderItem1, orderItem2);

            order1.TotalPrice = (orderItem1.Quantity * orderItem1.Price) + (orderItem2.Quantity * orderItem2.Price);

            context.SaveChanges();
        }
    }
}
