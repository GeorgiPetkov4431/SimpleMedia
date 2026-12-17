using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using static SimpleMedia.Common.ApplicationConstants;

namespace SimpleMedia.Data.Seeding.Utilities
{
    public static class IdentitySeeder
    {
        public static string[] DefaultRoles = { UserRoleName, AdminRoleName };

        public static void SeedRoles(IServiceProvider serviceProvider)
        {
            RoleManager<IdentityRole> roleManager = serviceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            foreach (string roleName in DefaultRoles)
            {
                bool roleExists = roleManager
                    .RoleExistsAsync(roleName)
                    .GetAwaiter()
                    .GetResult();
                if (roleExists)
                {
                    continue;
                }

                IdentityRole identityRole = new IdentityRole(roleName);
                IdentityResult result = roleManager
                    .CreateAsync(identityRole)
                    .GetAwaiter()
                    .GetResult();

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException($"Role {roleName} cannot be created!");
                }
            }
        }

        public static void SeedAdminUser(IServiceProvider serviceProvider,
            string adminUsername,
            string adminEmail,
            string adminPassword)
        {
            UserManager<IdentityUser> userManager = serviceProvider
                .GetRequiredService<UserManager<IdentityUser>>();

            IdentityUser? adminUser = userManager
                .FindByNameAsync(adminUsername)
                .GetAwaiter()
                .GetResult();

            if (adminUser != null)
            {
                return;
            }

            adminUser = new IdentityUser()
            {
                UserName = adminUsername,
                Email = adminEmail
            };

            IdentityResult result = userManager
                .CreateAsync(adminUser, adminPassword)
                .GetAwaiter()
                .GetResult();

            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Admin user {adminEmail} cannot be seeded!");
            }

            result = userManager
                .AddToRoleAsync(adminUser, AdminRoleName)
                .GetAwaiter()
                .GetResult();
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Admin user {adminEmail} cannot be added to role {AdminRoleName}!");
            }
        }
    }
}
