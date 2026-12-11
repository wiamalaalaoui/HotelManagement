using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Hotel.BackOffice.Models;

namespace Hotel.BackOffice.Data
{
    public class PaiementRepository
    {
        // AFFICHER LES PAIEMENTS

        public async Task<List<Paiement>> GetAllAsync()
        {
            var paiements = new List<Paiement>();

            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"
                SELECT
                    p.IdPaiement,
                    p.IdReservation,
                    p.Montant,
                    p.DatePaiement,
                    p.ModePaiement,
                    p.Reference,
                    p.Statut,
                    r.Reference,

                    COALESCE(
                        NULLIF(LTRIM(RTRIM(
                            c.Nom + ' ' + c.Prenom)), ''),
                        u.UserName,
                        N'Client inconnu'
                    ),

                    r.MontantTotal

                FROM dbo.Paiements p

                INNER JOIN dbo.Reservations r
                    ON p.IdReservation = r.IdReservation

                LEFT JOIN dbo.AspNetUsers u
                    ON r.ClientId = u.Id

                LEFT JOIN dbo.Clients c
                    ON r.ClientId = c.UtilisateurId

                ORDER BY p.DatePaiement DESC";

            using var commande = new SqlCommand(
                sql, connexion);

            using var reader =
                await commande.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                paiements.Add(new Paiement
                {
                    IdPaiement = reader.GetInt32(0),

                    IdReservation = reader.GetInt32(1),

                    Montant = reader.GetDecimal(2),

                    DatePaiement = reader.GetDateTime(3),

                    ModePaiement = reader.GetString(4),

                    Reference = reader.GetString(5),

                    Statut = reader.GetString(6),

                    ReferenceReservation = reader.GetString(7),

                    NomClient = reader.GetString(8),

                    MontantReservation = reader.GetDecimal(9)
                });
            }

            return paiements;
        }

        // CALCULER LE MONTANT DÉJÀ PAYÉ

        public async Task<decimal> GetMontantPayeAsync(
            int idReservation)
        {
            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"
                SELECT COALESCE(SUM(Montant), 0)

                FROM dbo.Paiements

                WHERE IdReservation = @IdReservation

                AND Statut = N'Validé'";

            using var commande = new SqlCommand(
                sql, connexion);

            commande.Parameters.Add(
                "@IdReservation",
                SqlDbType.Int).Value = idReservation;

            return Convert.ToDecimal(
                await commande.ExecuteScalarAsync());
        }

        // AJOUTER UN PAIEMENT

        public async Task AjouterAsync(Paiement paiement)
        {
            if (paiement.IdReservation <= 0)
            {
                throw new ArgumentException(
                    "Veuillez sélectionner une réservation.");
            }

            if (paiement.Montant <= 0 ||
                decimal.Round(paiement.Montant, 2)
                    != paiement.Montant)
            {
                throw new ArgumentException(
                    "Le montant du paiement est invalide.");
            }

            if (string.IsNullOrWhiteSpace(
                paiement.ModePaiement))
            {
                throw new ArgumentException(
                    "Veuillez sélectionner un mode de paiement.");
            }

            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            using var transaction = connexion.BeginTransaction(
                IsolationLevel.Serializable);

            string verification = @"
                SELECT MontantTotal

                FROM dbo.Reservations
                WITH (UPDLOCK, HOLDLOCK)

                WHERE IdReservation = @IdReservation

                AND Statut = N'Confirmée'";

            using var commandeVerification = new SqlCommand(
                verification, connexion, transaction);

            commandeVerification.Parameters.AddWithValue(
                "@IdReservation",
                paiement.IdReservation);

            object? resultat =
                await commandeVerification.ExecuteScalarAsync();

            if (resultat == null || resultat == DBNull.Value)
            {
                throw new InvalidOperationException(
                    "La réservation doit être confirmée.");
            }

            decimal montantTotal =
                Convert.ToDecimal(resultat);

            string sqlPaye = @"
                SELECT COALESCE(SUM(Montant), 0)

                FROM dbo.Paiements
                WITH (UPDLOCK, HOLDLOCK)

                WHERE IdReservation = @IdReservation

                AND Statut = N'Validé'";

            using var commandePaye = new SqlCommand(
                sqlPaye, connexion, transaction);

            commandePaye.Parameters.AddWithValue(
                "@IdReservation",
                paiement.IdReservation);

            decimal montantPaye = Convert.ToDecimal(
                await commandePaye.ExecuteScalarAsync());

            decimal reste = montantTotal - montantPaye;

            if (paiement.Montant > reste)
            {
                throw new InvalidOperationException(
                    $"Le reste à payer est de {reste:N2} DH.");
            }

            paiement.Reference =
                "PAY-" + Guid.NewGuid()
                .ToString("N").ToUpperInvariant();

            paiement.DatePaiement = DateTime.Now;

            paiement.Statut = "Validé";

            string sql = @"
                INSERT INTO dbo.Paiements
                (
                    IdReservation,
                    Montant,
                    DatePaiement,
                    ModePaiement,
                    Reference,
                    Statut
                )
                VALUES
                (
                    @IdReservation,
                    @Montant,
                    @DatePaiement,
                    @ModePaiement,
                    @Reference,
                    @Statut
                )";

            using var commande = new SqlCommand(
                sql, connexion, transaction);

            commande.Parameters.AddWithValue(
                "@IdReservation",
                paiement.IdReservation);

            var montant = commande.Parameters.Add(
                "@Montant",
                SqlDbType.Decimal);

            montant.Precision = 18;
            montant.Scale = 2;
            montant.Value = paiement.Montant;

            commande.Parameters.AddWithValue(
                "@DatePaiement",
                paiement.DatePaiement);

            commande.Parameters.AddWithValue(
                "@ModePaiement",
                paiement.ModePaiement);

            commande.Parameters.AddWithValue(
                "@Reference",
                paiement.Reference);

            commande.Parameters.AddWithValue(
                "@Statut",
                paiement.Statut);

            await commande.ExecuteNonQueryAsync();

            await transaction.CommitAsync();
        }
    }
}