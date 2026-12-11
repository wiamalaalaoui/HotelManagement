using System;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Identity;
using Hotel.BackOffice.Models;

namespace Hotel.BackOffice.Data
{
    public class AuthRepository
    {
        public async Task<Utilisateur?> ConnecterAsync(
            string email,
            string motDePasse)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(motDePasse))
            {
                return null;
            }

            using var connexion =
                new SqlConnection(
                    DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"

                SELECT
                    u.Id,
                    u.UserName,
                    u.Email,
                    u.PasswordHash,
                    u.EmailConfirmed,
                    r.Name

                FROM dbo.AspNetUsers u

                INNER JOIN dbo.AspNetUserRoles ur
                    ON u.Id = ur.UserId

                INNER JOIN dbo.AspNetRoles r
                    ON ur.RoleId = r.Id

                WHERE u.NormalizedEmail = @Email

                AND r.NormalizedName = N'ADMINISTRATEUR'

                AND u.EmailConfirmed = 1

                AND (
                    u.LockoutEnd IS NULL
                    OR u.LockoutEnd <= SYSDATETIMEOFFSET()
                );
            ";

            using var commande =
                new SqlCommand(sql, connexion);

            commande.Parameters.Add(
                "@Email", SqlDbType.NVarChar, 256)
                .Value = email.Trim().ToUpperInvariant();

            using var lecteur =
                await commande.ExecuteReaderAsync();

            if (!await lecteur.ReadAsync())
                return null;

            if (lecteur.IsDBNull(3))
                return null;

            var utilisateur = new Utilisateur
            {
                Id = lecteur.GetString(0),

                NomUtilisateur = lecteur.GetString(1),

                Email = lecteur.GetString(2),

                EmailConfirme = lecteur.GetBoolean(4),

                Role = lecteur.GetString(5)
            };

            string passwordHash =
                lecteur.GetString(3);

            var passwordHasher =
                new PasswordHasher<Utilisateur>();

            var resultat =
                passwordHasher.VerifyHashedPassword(
                    utilisateur,
                    passwordHash,
                    motDePasse);

            if (resultat ==
                PasswordVerificationResult.Failed)
            {
                return null;
            }

            return utilisateur;
        }
    }
}