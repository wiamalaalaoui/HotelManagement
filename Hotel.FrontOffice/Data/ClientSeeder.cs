using System;
using System.Linq;
using System.Threading.Tasks;
using Hotel.FrontOffice.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Hotel.FrontOffice.Data
{
    public static class ClientSeeder
    {
        public static async Task SynchroniserAsync(
            IServiceProvider services)
        {
            var context =
                services.GetRequiredService<ApplicationDbContext>();

            var userManager =
                services.GetRequiredService<UserManager<IdentityUser>>();

            var logger =
                services.GetRequiredService<ILogger<ApplicationDbContext>>();

            var utilisateurs =
                await userManager.Users.ToListAsync();

            foreach (var utilisateur in utilisateurs)
            {
                // IGNORER LES ADMINISTRATEURS

                var roles =
                    await userManager.GetRolesAsync(utilisateur);

                if (roles.Any(r => r != "Client"))
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(utilisateur.Email))
                {
                    continue;
                }

                await using var transaction =
                    await context.Database.BeginTransactionAsync();

                // VERIFIER SI LE PROFIL EXISTE DEJA

                bool profilExiste =
                    await context.Clients.AnyAsync(c =>
                        c.UtilisateurId == utilisateur.Id);

                // ATTRIBUER LE ROLE CLIENT

                if (!roles.Contains("Client"))
                {
                    var resultat =
                        await userManager.AddToRoleAsync(
                            utilisateur,
                            "Client");

                    if (!resultat.Succeeded)
                    {
                        throw new InvalidOperationException(
                            "Impossible d'attribuer le rôle Client : " +
                            string.Join(", ",
                                resultat.Errors.Select(
                                    e => e.Description)));
                    }
                }

                // CREER LE PROFIL SI NECESSAIRE

                if (!profilExiste)
                {
                    var client = new Client
                    {
                        UtilisateurId = utilisateur.Id,

                        Nom = "Non renseigné",

                        Prenom = "Non renseigné",

                        Email = utilisateur.Email,

                        Telephone =
                            utilisateur.PhoneNumber ?? "",

                        Adresse = "",

                        Ville = "",

                        Pays = "Maroc",

                        DateInscription = DateTime.Now,

                        EstActif = true
                    };

                    context.Clients.Add(client);

                    await context.SaveChangesAsync();

                    logger.LogInformation(
                        "Un ancien compte client a été synchronisé.");
                }

                await transaction.CommitAsync();
            }

            logger.LogInformation(
                "Synchronisation des comptes clients terminée.");
        }
    }
}