using ClassDemo.Models;
using Microsoft.AspNetCore.Identity;
using static ClassDemo.Const;

namespace ClassDemo.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var userManager = serviceProvider.GetService<UserManager<IdentityUser>>();
            using var roleManager = serviceProvider.GetService<RoleManager<IdentityRole>>();
            using var context = serviceProvider.GetService<ApplicationDbContext>();

            if (userManager == null) throw new Exception("UserManager is null");
            if (roleManager == null) throw new Exception("RoleManager is null");
            if (context == null) throw new Exception("DbContext is null");

            var adminRole = await _ensureRoleAsync(roleManager, Role.Admin);
            var managerRole = await _ensureRoleAsync(roleManager, Role.Manager);

            var adminUser = await _ensureUserAsync(userManager, "admin@admin.com", "Password1!");
            await _ensureUserHasRole(userManager, adminUser, adminRole);
            await _ensureUserHasRole(userManager, adminUser, managerRole);

            var managerUser = await _ensureUserAsync(userManager, "manager@manager.com", "Password1!");
            await _ensureUserHasRole(userManager, managerUser, managerRole);

            if (!context.Course.Any())
            {
                var c1 = new Course()
                {
                    Name = "Seeded Course"
                };
                context.Course.Add(c1);
            }

            await context.SaveChangesAsync();
        }

        private static async Task<IdentityUser> _ensureUserAsync(UserManager<IdentityUser> userManager, string userName, string password)
        {
            var user = await userManager.FindByNameAsync(userName);
            if (user != null)
            {
                return user;
            }

            user = new IdentityUser()
            {
                UserName = userName,
                EmailConfirmed = true,
            };

            var ir = await userManager.CreateAsync(user, password);
            if (!ir.Succeeded)
            {
                throw new Exception("Could not create user; try a stronger password");
            }
            return user;
        }

        private static async Task<IdentityRole> _ensureRoleAsync(RoleManager<IdentityRole> roleManager, string roleName)
        {
            var role = await roleManager.FindByNameAsync(roleName);
            if (role == null)
            {
                role = new IdentityRole(roleName);
                var result = await roleManager.CreateAsync(role);
                if (!result.Succeeded)
                {
                    throw new Exception($"Could not create role \"{roleName}\"");
                }
            }
            return role;
        }

        private static async Task<bool> _ensureUserHasRole(UserManager<IdentityUser> userManager, IdentityUser user, IdentityRole role)
        {
            bool isInRole = await userManager.IsInRoleAsync(user, role.Name!);
            if (isInRole)
            {
                return true;
            }

            var result = await userManager.AddToRoleAsync(user, role.Name!);
            if (!result.Succeeded)
            {
                throw new Exception($"Could not add user {user.UserName} to role \"{role.Name}\"");
            }
            return true;
        }
    }
}
