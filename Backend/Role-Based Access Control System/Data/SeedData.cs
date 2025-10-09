using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Role_Based_Access_Control_System.Models;

namespace Role_Based_Access_Control_System.Data
{
    public class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

            var passwordHasher = new PasswordHasher<User>();

            // --- Seed Roles ---
            if (!context.Roles.Any())
            {
                context.Roles.AddRange(
                    new Role { Id = 1, Name = "Admin" },
                    new Role { Id = 2, Name = "Editor" },
                    new Role { Id = 3, Name = "Viewer" }
                );
                context.SaveChanges();
            }

            // --- Seed Admin User ---
            if (!context.Users.Any(u => u.Username == "admin"))
            {
                var adminUser = new User
                {
                    Username = "admin"
                };
                adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, "Admin@123");

                context.Users.Add(adminUser);
                context.SaveChanges();

                // Assign Admin role
                var adminRole = context.Roles.First(r => r.Name == "Admin");
                context.UserRoles.Add(new UserRole
                {
                    UserId = adminUser.Id,
                    RoleId = adminRole.Id
                });

                context.SaveChanges();
            }
        }
    }
}
