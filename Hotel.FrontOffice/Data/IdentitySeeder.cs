using Microsoft.AspNetCore.Identity;

namespace Hotel.FrontOffice.Data
{
    public static class IdentitySeeder
    {
        public static async Task InitialiserAsync(
            IServiceProvider services)
        {
            var roleManager =
                services.GetRequiredService<
                    RoleManager<IdentityRole>>();

            var userManager =
                services.GetRequiredService<
                    UserManager<IdentityUser>>();

            var configuration =
                services.GetRequiredService<IConfiguration>();

            string[] roles =
            {
                "Administrateur",
                "Client"
            };

            foreach (string role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var resultatRole =
                        await roleManager.CreateAsync(
                            new IdentityRole(role));

                    if (!resultatRole.Succeeded)
                    {
                        throw new InvalidOperationException(
                            string.Join(", ",
                                resultatRole.Errors.Select(
                                    e => e.Description)));
                    }
                }
            }

            string? email =
                configuration["AdminSettings:Email"];

            string? motDePasse =
                configuration["AdminSettings:Password"];

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(motDePasse))
            {
                return;
            }

            var administrateur =
                await userManager.FindByEmailAsync(email);

            if (administrateur == null)
            {
                administrateur = new IdentityUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var resultat =
                    await userManager.CreateAsync(
                        administrateur,
                        motDePasse);

                if (!resultat.Succeeded)
                {
                    throw new InvalidOperationException(
                        string.Join(", ",
                            resultat.Errors.Select(
                                e => e.Description)));
                }
            }
            else if (!await userManager.IsInRoleAsync(
                administrateur, "Administrateur"))
            {
                throw new InvalidOperationException(
                    "Cette adresse appartient déjà à un compte. " +
                    "Utilisez une autre adresse pour l'administrateur.");
            }

            if (!await userManager.IsInRoleAsync(
                administrateur, "Administrateur"))
            {
                var resultat =
                    await userManager.AddToRoleAsync(
                        administrateur,
                        "Administrateur");

                if (!resultat.Succeeded)
                {
                    throw new InvalidOperationException(
                        string.Join(", ",
                            resultat.Errors.Select(
                                e => e.Description)));
                }
            }
        }
    }
}