using Microsoft.AspNetCore.Identity;
using MobileStore.Models;

namespace MobileStore.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Create roles
            string[] roles = new string[] { "Admin", "Customer" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Create admin user
            // Create admin user
            string adminEmail = "admin@admin.com";
            string adminPassword = "Admin@123";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Add sample categories and products if empty
            if (!context.Categories.Any())
            {
                var categories = new Category[]
                {
                    new Category { Name = "Smartphones", Description = "Latest smartphones" },
                    new Category { Name = "Feature Phones", Description = "Basic phones" }
                };
                context.Categories.AddRange(categories);
                await context.SaveChangesAsync();

                var products = new Product[]
                {
                    new Product {
                        Name = "iPhone 14",
                        Description = "Apple iPhone 14",
                        Price = 79999,
                        Stock = 10,
                        CategoryId = categories[0].Id,
                        ImageUrl = "/images/iphone14.jpg"
                    },
                    new Product {
                        Name = "Samsung Galaxy S23",
                        Description = "Samsung flagship",
                        Price = 74999,
                        Stock = 15,
                        CategoryId = categories[0].Id,
                        ImageUrl = "/images/s23.jpg"
                    },
                    new Product {
                        Name = "Nokia 105",
                        Description = "Durable feature phone",
                        Price = 1999,
                        Stock = 50,
                        CategoryId = categories[1].Id,
                        ImageUrl = "/images/nokia105.jpg"
                    }
                };
                context.Products.AddRange(products);
                await context.SaveChangesAsync();
            }
        }
    }
}