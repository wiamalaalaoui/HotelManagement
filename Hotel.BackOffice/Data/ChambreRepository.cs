using Microsoft.Data.SqlClient;
using Hotel.BackOffice.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hotel.BackOffice.Data
{
    public class ChambreRepository
    {
        public async Task<List<Chambre>> GetAllAsync()
        {
            var chambres = new List<Chambre>();

            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"SELECT IdChambre, Numero, Etage,
                           Capacite, Description, Statut,
                           TypeChambre, PrixParNuit, ImageUrl,
                           IdTypeChambre
                           FROM dbo.Chambres
                           ORDER BY Numero";

            using var commande = new SqlCommand(sql, connexion);
            using var reader = await commande.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                chambres.Add(new Chambre
                {
                    IdChambre = reader.GetInt32(0),
                    Numero = reader.GetString(1),
                    Etage = reader.GetInt32(2),
                    Capacite = reader.GetInt32(3),
                    Description = reader.GetString(4),
                    Statut = reader.GetString(5),
                    TypeChambre = reader.GetString(6),
                    PrixParNuit = reader.GetDecimal(7),
                    ImageUrl = reader.GetString(8),
                    IdTypeChambre = reader.IsDBNull(9)
                        ? null : reader.GetInt32(9)
                });
            }

            return chambres;
        }

        public async Task AjouterAsync(Chambre chambre)
        {
            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"INSERT INTO dbo.Chambres
                (Numero, Etage, Capacite, Description,
                 Statut, TypeChambre, PrixParNuit, ImageUrl,
                 IdTypeChambre)
                VALUES
                (@Numero, @Etage, @Capacite, @Description,
                 @Statut, @TypeChambre, @PrixParNuit, @ImageUrl,
                 @IdTypeChambre)";

            using var commande = new SqlCommand(sql, connexion);

            AjouterParametres(commande, chambre);

            await commande.ExecuteNonQueryAsync();
        }

        public async Task ModifierAsync(Chambre chambre)
        {
            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"UPDATE dbo.Chambres SET
                Numero = @Numero,
                Etage = @Etage,
                Capacite = @Capacite,
                Description = @Description,
                Statut = @Statut,
                TypeChambre = @TypeChambre,
                PrixParNuit = @PrixParNuit,
                ImageUrl = @ImageUrl,
                IdTypeChambre = @IdTypeChambre
                WHERE IdChambre = @IdChambre";

            using var commande = new SqlCommand(sql, connexion);

            AjouterParametres(commande, chambre);

            commande.Parameters.AddWithValue(
                "@IdChambre", chambre.IdChambre);

            await commande.ExecuteNonQueryAsync();
        }

        public async Task SupprimerAsync(int id)
        {
            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"DELETE FROM dbo.Chambres
                WHERE IdChambre = @Id
                AND NOT EXISTS
                (
                    SELECT 1 FROM dbo.Reservations
                    WHERE IdChambre = @Id
                )";

            using var commande = new SqlCommand(sql, connexion);

            commande.Parameters.AddWithValue("@Id", id);

            int lignes = await commande.ExecuteNonQueryAsync();

            if (lignes == 0)
            {
                throw new InvalidOperationException(
                    "Suppression impossible : chambre inexistante ou liée à des réservations.");
            }
        }

        private void AjouterParametres(
            SqlCommand commande, Chambre chambre)
        {
            commande.Parameters.AddWithValue(
                "@Numero", chambre.Numero);

            commande.Parameters.AddWithValue(
                "@Etage", chambre.Etage);

            commande.Parameters.AddWithValue(
                "@Capacite", chambre.Capacite);

            commande.Parameters.AddWithValue(
                "@Description", chambre.Description);

            commande.Parameters.AddWithValue(
                "@Statut", chambre.Statut);

            commande.Parameters.AddWithValue(
                "@TypeChambre", chambre.TypeChambre);

            var prix = commande.Parameters.Add(
                "@PrixParNuit", System.Data.SqlDbType.Decimal);

            prix.Precision = 18;
            prix.Scale = 2;
            prix.Value = chambre.PrixParNuit;

            commande.Parameters.AddWithValue(
                "@ImageUrl", chambre.ImageUrl);

            commande.Parameters.Add(
                "@IdTypeChambre", System.Data.SqlDbType.Int)
                .Value = (object?)chambre.IdTypeChambre
                         ?? DBNull.Value;
        }
    }
}