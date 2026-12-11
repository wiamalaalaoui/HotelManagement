using Microsoft.Data.SqlClient;
using Hotel.BackOffice.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hotel.BackOffice.Data
{
    public class TypeChambreRepository
    {
        public async Task<List<TypeChambre>> GetAllAsync()
        {
            var types = new List<TypeChambre>();

            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"SELECT IdTypeChambre, Nom,
                           Description, Capacite
                           FROM dbo.TypesChambres
                           ORDER BY Nom";

            using var commande = new SqlCommand(sql, connexion);
            using var reader = await commande.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                types.Add(new TypeChambre
                {
                    IdTypeChambre = reader.GetInt32(0),
                    Nom = reader.GetString(1),
                    Description = reader.GetString(2),
                    Capacite = reader.GetInt32(3)
                });
            }

            return types;
        }

        public async Task AjouterAsync(TypeChambre type)
        {
            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"INSERT INTO dbo.TypesChambres
                           (Nom, Description, Capacite)
                           VALUES
                           (@Nom, @Description, @Capacite)";

            using var commande = new SqlCommand(sql, connexion);

            commande.Parameters.AddWithValue("@Nom", type.Nom);
            commande.Parameters.AddWithValue("@Description", type.Description);
            commande.Parameters.AddWithValue("@Capacite", type.Capacite);

            await commande.ExecuteNonQueryAsync();
        }

        public async Task ModifierAsync(TypeChambre type)
        {
            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"UPDATE dbo.TypesChambres
                           SET Nom = @Nom,
                               Description = @Description,
                               Capacite = @Capacite
                           WHERE IdTypeChambre = @Id";

            using var commande = new SqlCommand(sql, connexion);

            commande.Parameters.AddWithValue("@Id", type.IdTypeChambre);
            commande.Parameters.AddWithValue("@Nom", type.Nom);
            commande.Parameters.AddWithValue("@Description", type.Description);
            commande.Parameters.AddWithValue("@Capacite", type.Capacite);

            await commande.ExecuteNonQueryAsync();
        }

        public async Task SupprimerAsync(int id)
        {
            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"DELETE FROM dbo.TypesChambres
                           WHERE IdTypeChambre = @Id
                           AND NOT EXISTS
                           (
                               SELECT 1 FROM dbo.Chambres
                               WHERE IdTypeChambre = @Id
                           )
                           AND NOT EXISTS
                           (
                               SELECT 1 FROM dbo.Tarifs
                               WHERE IdTypeChambre = @Id
                           )";

            using var commande = new SqlCommand(sql, connexion);

            commande.Parameters.AddWithValue("@Id", id);

            int lignes = await commande.ExecuteNonQueryAsync();

            if (lignes == 0)
            {
                throw new InvalidOperationException(
                    "Type inexistant ou associé à des chambres ou tarifs.");
            }
        }
    }
}