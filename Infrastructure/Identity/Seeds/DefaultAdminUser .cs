using Domain.Enums;
using Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Seeds
{
    public static class DefaultAdminUser
    {
        public static async Task SeedAsync(UserManager<ApplicationUser> userManager)
        {
            ApplicationUser user = new()
            {
                Name = "Admin",
                LastName = "----",
                Email = "Admin@email.com",
                EmailConfirmed = true,
                PhoneNumber = "809-000-0000",
                PhoneNumberConfirmed = true,
                UserName = "Admin1",
                IsActiveAccount = true
            };

            if (userManager.Users.All(u => u.Id != user.Id))
            {
                var entityUser = await userManager.FindByEmailAsync(user.Email);
                if (entityUser == null)
                {
                    await userManager.CreateAsync(user, "123Admin#");
                    await userManager.AddToRoleAsync(user, Roles.Admin.ToString());
                }
            }

        }
    }
}
