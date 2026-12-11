using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Hotel.BackOffice.Models;

namespace Hotel.BackOffice.Data
{
    public class AlerteRepository
    {
        // AFFICHER LES ALERTES

        public async Task<List<Alerte>> GetAllAsync()
        {
            var alertes = new List<Alerte>();

            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"
                SELECT
                    a.IdAlerte,
                    a.Titre,
                    a.Message,
                    a.Type,
                    a.DateCreation,
                    a.EstLue,
                    a.IdReservation,
                    COALESCE(r.Reference, '')

                FROM dbo.Alertes a

                LEFT JOIN dbo.Reservations r
                    ON a.IdReservation = r.IdReservation

                ORDER BY a.EstLue ASC,
                         a.DateCreation DESC";

            using var commande = new SqlCommand(
                sql, connexion);

            using var reader =
                await commande.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                alertes.Add(new Alerte
                {
                    IdAlerte = reader.GetInt32(0),

                    Titre = reader.GetString(1),

                    Message = reader.GetString(2),

                    Type = reader.GetString(3),

                    DateCreation = reader.GetDateTime(4),

                    EstLue = reader.GetBoolean(5),

                    IdReservation = reader.IsDBNull(6)
                        ? null
                        : reader.GetInt32(6),

                    ReferenceReservation =
                        reader.GetString(7)
                });
            }

            return alertes;
        }

        // AJOUTER UNE ALERTE

        public async Task AjouterAsync(Alerte alerte)
        {
            if (string.IsNullOrWhiteSpace(alerte.Titre) ||
                string.IsNullOrWhiteSpace(alerte.Message) ||
                string.IsNullOrWhiteSpace(alerte.Type))
            {
                throw new ArgumentException(
                    "Les informations de l'alerte sont obligatoires.");
            }

            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"
                INSERT INTO dbo.Alertes
                (
                    Titre,
                    Message,
                    Type,
                    DateCreation,
                    EstLue,
                    IdReservation
                )
                VALUES
                (
                    @Titre,
                    @Message,
                    @Type,
                    @DateCreation,
                    @EstLue,
                    @IdReservation
                )";

            using var commande = new SqlCommand(
                sql, connexion);

            commande.Parameters.AddWithValue(
                "@Titre", alerte.Titre);

            commande.Parameters.AddWithValue(
                "@Message", alerte.Message);

            commande.Parameters.AddWithValue(
                "@Type", alerte.Type);

            commande.Parameters.AddWithValue(
                "@DateCreation", DateTime.Now);

            commande.Parameters.AddWithValue(
                "@EstLue", false);

            commande.Parameters.Add(
                "@IdReservation",
                SqlDbType.Int).Value =
                    (object?)alerte.IdReservation
                    ?? DBNull.Value;

            await commande.ExecuteNonQueryAsync();
        }

        // CHANGER LE STATUT DE LECTURE

        public async Task ChangerStatutAsync(
            int idAlerte, bool estLue)
        {
            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"
                UPDATE dbo.Alertes

                SET EstLue = @EstLue

                WHERE IdAlerte = @IdAlerte";

            using var commande = new SqlCommand(
                sql, connexion);

            commande.Parameters.AddWithValue(
                "@IdAlerte", idAlerte);

            commande.Parameters.AddWithValue(
                "@EstLue", estLue);

            await commande.ExecuteNonQueryAsync();
        }

        // TOUT MARQUER COMME LU

        public async Task ToutMarquerCommeLuAsync()
        {
            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"
                UPDATE dbo.Alertes

                SET EstLue = 1

                WHERE EstLue = 0";

            using var commande = new SqlCommand(
                sql, connexion);

            await commande.ExecuteNonQueryAsync();
        }

        // SUPPRIMER UNE ALERTE

        public async Task SupprimerAsync(int idAlerte)
        {
            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"
                DELETE FROM dbo.Alertes

                WHERE IdAlerte = @IdAlerte";

            using var commande = new SqlCommand(
                sql, connexion);

            commande.Parameters.AddWithValue(
                "@IdAlerte", idAlerte);

            await commande.ExecuteNonQueryAsync();
        }

        // COMPTER LES ALERTES NON LUES

        public async Task<int> GetNombreNonLuesAsync()
        {
            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"
                SELECT COUNT(*)

                FROM dbo.Alertes

                WHERE EstLue = 0";

            using var commande = new SqlCommand(
                sql, connexion);

            return Convert.ToInt32(
                await commande.ExecuteScalarAsync());
        }
    }
}