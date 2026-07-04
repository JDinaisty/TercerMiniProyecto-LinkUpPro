using Domain.Enums;
using Identity.Entities;
using Microsoft.AspNetCore.Identity;

namespace Identity.Seeds
{
    public static class DefaultBasicUser
    {
        public static async Task SeedAsync(UserManager<ApplicationUser> userManager)
        {
            string emailTarget = "sabielmendez5@gmail.com";

            // Buscamos directamente si ya existe este usuario por su correo
            var existingUser = await userManager.FindByEmailAsync(emailTarget);

            if (existingUser == null)
            {
                ApplicationUser user = new()
                {
                    Name = "Johnny",
                    LastName = "De La Paz",
                    Email = emailTarget,
                    EmailConfirmed = true,
                    PhoneNumber = "849-531-3889",
                    PhoneNumberConfirmed = true,
                    UserName = "JDeLaPaz",
                    IsActiveAccount = true
                };

                // Creamos el usuario e inyectamos el hash de la contraseña una sola vez
                var result = await userManager.CreateAsync(user, "Sabiel77xz#");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, Roles.User.ToString());
                }
            }
        }

    }
}
