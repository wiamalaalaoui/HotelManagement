using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Hotel.BackOffice.Models;
using Hotel.BackOffice.Services;

namespace Hotel.BackOffice.Data
{
    public class ReservationRepository
    {
        private readonly TarifService _tarifService = new();

        // AFFICHER LES RESERVATIONS

        public async Task<List<Reservation>> GetAllAsync()
        {
            var reservations = new List<Reservation>();

            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"
                SELECT
                    r.IdReservation,
                    r.Reference,
                    r.ClientId,
                    r.IdChambre,
                    r.DateReservation,
                    r.DateArrivee,
                    r.DateDepart,
                    r.NombrePersonnes,
                    r.MontantTotal,
                    r.Statut,
                    r.QrCode,

                    COALESCE(
                        NULLIF(LTRIM(RTRIM(
                            c.Nom + ' ' + c.Prenom)), ''),
                        u.UserName,
                        N'Client inconnu'
                    ),

                    CASE
                        WHEN u.EmailConfirmed = 1
                        THEN COALESCE(u.Email, '')
                        ELSE ''
                    END,

                    COALESCE(ch.Numero, N'Non renseignée'),

                    COALESCE(ch.TypeChambre, '')

                FROM dbo.Reservations r

                LEFT JOIN dbo.AspNetUsers u
                    ON r.ClientId = u.Id

                LEFT JOIN dbo.Clients c
                    ON r.ClientId = c.UtilisateurId

                LEFT JOIN dbo.Chambres ch
                    ON r.IdChambre = ch.IdChambre

                ORDER BY r.DateReservation DESC";

            using var commande = new SqlCommand(
                sql, connexion);

            using var reader =
                await commande.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                reservations.Add(new Reservation
                {
                    IdReservation = reader.GetInt32(0),

                    Reference = reader.GetString(1),

                    ClientId = reader.GetString(2),

                    IdChambre = reader.GetInt32(3),

                    DateReservation = reader.GetDateTime(4),

                    DateArrivee = reader.GetDateTime(5),

                    DateDepart = reader.GetDateTime(6),

                    NombrePersonnes = reader.GetInt32(7),

                    MontantTotal = reader.GetDecimal(8),

                    Statut = reader.GetString(9),

                    QrCode = reader.IsDBNull(10)
                        ? ""
                        : reader.GetString(10),

                    NomClient = reader.GetString(11),

                    EmailClient = reader.GetString(12),

                    NumeroChambre = reader.GetString(13),

                    TypeChambre = reader.GetString(14)
                });
            }

            return reservations;
        }

        // AJOUTER UNE RESERVATION

        public async Task AjouterAsync(
            Reservation reservation)
        {
            Valider(reservation);

            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            using var transaction = connexion.BeginTransaction(
                IsolationLevel.Serializable);

            await VerifierClientAsync(
                connexion,
                transaction,
                reservation.ClientId);

            Chambre chambre =
                await VerifierDisponibiliteAsync(
                    connexion,
                    transaction,
                    reservation);

            // CALCUL AVEC LES TARIFS SAISONNIERS

            reservation.MontantTotal =
                await _tarifService.CalculerMontantAsync(
                    chambre,
                    reservation.DateArrivee,
                    reservation.DateDepart,
                    connexion,
                    transaction);

            if (reservation.MontantTotal <= 0)
            {
                throw new InvalidOperationException(
                    "Le montant de la réservation est invalide.");
            }

            reservation.Statut = "En attente";

            reservation.Reference =
                "RES-" + Guid.NewGuid()
                .ToString("N").ToUpperInvariant();

            reservation.DateReservation = DateTime.Now;

            reservation.QrCode = "";

            string sql = @"
                INSERT INTO dbo.Reservations
                (
                    Reference,
                    ClientId,
                    IdChambre,
                    DateReservation,
                    DateArrivee,
                    DateDepart,
                    NombrePersonnes,
                    MontantTotal,
                    Statut,
                    QrCode
                )
                VALUES
                (
                    @Reference,
                    @ClientId,
                    @IdChambre,
                    @DateReservation,
                    @DateArrivee,
                    @DateDepart,
                    @NombrePersonnes,
                    @MontantTotal,
                    @Statut,
                    @QrCode
                )";

            using var commande = new SqlCommand(
                sql, connexion, transaction);

            AjouterParametres(commande, reservation);

            commande.Parameters.AddWithValue(
                "@Reference", reservation.Reference);

            commande.Parameters.AddWithValue(
                "@ClientId", reservation.ClientId);

            commande.Parameters.AddWithValue(
                "@DateReservation", reservation.DateReservation);

            commande.Parameters.AddWithValue(
                "@Statut", reservation.Statut);

            commande.Parameters.AddWithValue(
                "@QrCode", "");

            await commande.ExecuteNonQueryAsync();

            await transaction.CommitAsync();
        }

        // MODIFIER UNE RESERVATION

        public async Task ModifierAsync(
            Reservation reservation)
        {
            Valider(reservation);

            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            using var transaction = connexion.BeginTransaction(
                IsolationLevel.Serializable);

            string verification = @"
                SELECT IdChambre,
                       DateArrivee,
                       DateDepart,
                       MontantTotal,
                       ClientId

                FROM dbo.Reservations
                WITH (UPDLOCK, HOLDLOCK)

                WHERE IdReservation = @IdReservation

                AND Statut = N'En attente'

                AND DateArrivee >= CAST(GETDATE() AS DATE)

                AND NOT EXISTS
                (
                    SELECT 1
                    FROM dbo.Paiements p
                    WHERE p.IdReservation =
                        dbo.Reservations.IdReservation
                )";

            int ancienneChambre;

            DateTime ancienneArrivee;

            DateTime ancienDepart;

            decimal ancienMontant;

            string ancienClientId;

            using (var commandeVerification = new SqlCommand(
                verification, connexion, transaction))
            {
                commandeVerification.Parameters.AddWithValue(
                    "@IdReservation",
                    reservation.IdReservation);

                using var reader =
                    await commandeVerification.ExecuteReaderAsync();

                if (!await reader.ReadAsync())
                {
                    throw new InvalidOperationException(
                        "Seules les réservations en attente, " +
                        "non payées et à venir sont modifiables.");
                }

                ancienneChambre = reader.GetInt32(0);

                ancienneArrivee = reader.GetDateTime(1);

                ancienDepart = reader.GetDateTime(2);

                ancienMontant = reader.GetDecimal(3);

                ancienClientId = reader.GetString(4);
            }

            if (reservation.ClientId != ancienClientId)
            {
                throw new InvalidOperationException(
                    "Le client de la réservation ne peut pas être changé.");
            }

            Chambre chambre =
                await VerifierDisponibiliteAsync(
                    connexion,
                    transaction,
                    reservation);

            bool memeSejour =
                ancienneChambre == reservation.IdChambre
                &&
                ancienneArrivee.Date ==
                    reservation.DateArrivee.Date
                &&
                ancienDepart.Date ==
                    reservation.DateDepart.Date;

            // CONSERVER LE PRIX SI LE SEJOUR
            // N'A PAS CHANGE

            if (memeSejour)
            {
                reservation.MontantTotal = ancienMontant;
            }
            else
            {
                reservation.MontantTotal =
                    await _tarifService.CalculerMontantAsync(
                        chambre,
                        reservation.DateArrivee,
                        reservation.DateDepart,
                        connexion,
                        transaction);
            }

            if (reservation.MontantTotal <= 0)
            {
                throw new InvalidOperationException(
                    "Le montant de la réservation est invalide.");
            }

            string sql = @"
                UPDATE dbo.Reservations

                SET IdChambre = @IdChambre,
                    DateArrivee = @DateArrivee,
                    DateDepart = @DateDepart,
                    NombrePersonnes = @NombrePersonnes,
                    MontantTotal = @MontantTotal,
                    QrCode = ''

                WHERE IdReservation = @IdReservation

                AND Statut = N'En attente'";

            using var commande = new SqlCommand(
                sql, connexion, transaction);

            AjouterParametres(commande, reservation);

            commande.Parameters.AddWithValue(
                "@IdReservation",
                reservation.IdReservation);

            int lignes =
                await commande.ExecuteNonQueryAsync();

            if (lignes == 0)
            {
                throw new InvalidOperationException(
                    "Modification impossible.");
            }

            await transaction.CommitAsync();
        }

        // VERIFIER LE CLIENT

        private async Task VerifierClientAsync(
            SqlConnection connexion,
            SqlTransaction transaction,
            string clientId)
        {
            string sql = @"
                SELECT COUNT(*)

                FROM dbo.Clients c

                INNER JOIN dbo.AspNetUsers u
                    ON c.UtilisateurId = u.Id

                WHERE c.UtilisateurId = @ClientId

                AND c.EstActif = 1";

            using var commande = new SqlCommand(
                sql, connexion, transaction);

            commande.Parameters.AddWithValue(
                "@ClientId", clientId);

            int nombre = Convert.ToInt32(
                await commande.ExecuteScalarAsync());

            if (nombre == 0)
            {
                throw new InvalidOperationException(
                    "Le client doit être actif et associé " +
                    "à un compte utilisateur.");
            }
        }

        // VERIFIER LA DISPONIBILITE

        private async Task<Chambre> VerifierDisponibiliteAsync(
            SqlConnection connexion,
            SqlTransaction transaction,
            Reservation reservation)
        {
            string sql = @"
                SELECT
                    ch.IdChambre,
                    ch.Numero,
                    ch.TypeChambre,
                    ch.IdTypeChambre,
                    ch.PrixParNuit,
                    ch.Capacite,
                    ch.Statut

                FROM dbo.Chambres ch
                WITH (UPDLOCK, HOLDLOCK)

                WHERE ch.IdChambre = @IdChambre

                AND ch.Statut = N'Disponible'

                AND ch.Capacite >= @NombrePersonnes

                AND ch.PrixParNuit > 0

                AND NOT EXISTS
                (
                    SELECT 1

                    FROM dbo.Reservations r
                    WITH (UPDLOCK, HOLDLOCK)

                    WHERE r.IdChambre = ch.IdChambre

                    AND r.IdReservation <> @IdReservation

                    AND r.Statut IN
                        (N'En attente', N'Confirmée')

                    AND r.DateArrivee < @DateDepart

                    AND r.DateDepart > @DateArrivee
                )";

            using var commande = new SqlCommand(
                sql, connexion, transaction);

            commande.Parameters.AddWithValue(
                "@IdChambre", reservation.IdChambre);

            commande.Parameters.AddWithValue(
                "@IdReservation", reservation.IdReservation);

            commande.Parameters.AddWithValue(
                "@NombrePersonnes", reservation.NombrePersonnes);

            commande.Parameters.AddWithValue(
                "@DateArrivee", reservation.DateArrivee.Date);

            commande.Parameters.AddWithValue(
                "@DateDepart", reservation.DateDepart.Date);

            using var reader =
                await commande.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                throw new InvalidOperationException(
                    "La chambre est indisponible pour ces dates " +
                    "ou sa capacité est insuffisante.");
            }

            return new Chambre
            {
                IdChambre = reader.GetInt32(0),

                Numero = reader.GetString(1),

                TypeChambre = reader.GetString(2),

                IdTypeChambre = reader.IsDBNull(3)
                    ? null
                    : reader.GetInt32(3),

                PrixParNuit = reader.GetDecimal(4),

                Capacite = reader.GetInt32(5),

                Statut = reader.GetString(6)
            };
        }

        // CONFIRMER UNE RESERVATION

        public async Task ConfirmerAsync(int idReservation)
        {
            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            using var transaction = connexion.BeginTransaction(
                IsolationLevel.Serializable);

            string sql = @"
                UPDATE r

                SET Statut = N'Confirmée'

                FROM dbo.Reservations r

                INNER JOIN dbo.Chambres ch
                    ON r.IdChambre = ch.IdChambre

                WHERE r.IdReservation = @IdReservation

                AND r.Statut = N'En attente'

                AND r.DateArrivee >= CAST(GETDATE() AS DATE)

                AND r.DateDepart > r.DateArrivee

                AND r.MontantTotal > 0

                AND ch.Statut = N'Disponible'

                AND r.NombrePersonnes >= 1

                AND r.NombrePersonnes <= ch.Capacite

                AND NOT EXISTS
                (
                    SELECT 1
                    FROM dbo.Reservations autre

                    WHERE autre.IdChambre = r.IdChambre

                    AND autre.IdReservation <> r.IdReservation

                    AND autre.Statut IN
                        (N'En attente', N'Confirmée')

                    AND autre.DateArrivee < r.DateDepart

                    AND autre.DateDepart > r.DateArrivee
                )";

            using var commande = new SqlCommand(
                sql, connexion, transaction);

            commande.Parameters.AddWithValue(
                "@IdReservation", idReservation);

            int lignes =
                await commande.ExecuteNonQueryAsync();

            if (lignes == 0)
            {
                throw new InvalidOperationException(
                    "Confirmation impossible : réservation " +
                    "invalide ou chambre indisponible.");
            }

            await transaction.CommitAsync();
        }

        // ANNULER UNE RESERVATION

        public async Task AnnulerAsync(int idReservation)
        {
            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            using var transaction = connexion.BeginTransaction(
                IsolationLevel.Serializable);

            string sql = @"
                UPDATE dbo.Reservations

                SET Statut = N'Annulée',
                    QrCode = ''

                WHERE IdReservation = @IdReservation

                AND Statut IN
                    (N'En attente', N'Confirmée')

                AND DateArrivee >= CAST(GETDATE() AS DATE)

                AND NOT EXISTS
                (
                    SELECT 1
                    FROM dbo.Paiements p
                    WHERE p.IdReservation =
                        dbo.Reservations.IdReservation
                )";

            using var commande = new SqlCommand(
                sql, connexion, transaction);

            commande.Parameters.AddWithValue(
                "@IdReservation", idReservation);

            int lignes =
                await commande.ExecuteNonQueryAsync();

            if (lignes == 0)
            {
                throw new InvalidOperationException(
                    "Annulation impossible. Vérifiez le statut, " +
                    "les dates et les paiements.");
            }

            await transaction.CommitAsync();
        }

        // PARAMETRES SQL

        private void AjouterParametres(
            SqlCommand commande,
            Reservation reservation)
        {
            commande.Parameters.Add(
                "@IdChambre",
                SqlDbType.Int).Value =
                reservation.IdChambre;

            commande.Parameters.Add(
                "@DateArrivee",
                SqlDbType.DateTime2).Value =
                reservation.DateArrivee.Date;

            commande.Parameters.Add(
                "@DateDepart",
                SqlDbType.DateTime2).Value =
                reservation.DateDepart.Date;

            commande.Parameters.Add(
                "@NombrePersonnes",
                SqlDbType.Int).Value =
                reservation.NombrePersonnes;

            var montant = commande.Parameters.Add(
                "@MontantTotal", SqlDbType.Decimal);

            montant.Precision = 18;

            montant.Scale = 2;

            montant.Value = reservation.MontantTotal;
        }

        // VALIDATION

        private void Valider(Reservation reservation)
        {
            if (string.IsNullOrWhiteSpace(
                reservation.ClientId))
            {
                throw new ArgumentException(
                    "Veuillez sélectionner un client.");
            }

            if (reservation.IdChambre <= 0)
            {
                throw new ArgumentException(
                    "Veuillez sélectionner une chambre.");
            }

            if (reservation.DateArrivee.Date < DateTime.Today)
            {
                throw new ArgumentException(
                    "La date d'arrivée est invalide.");
            }

            if (reservation.DateDepart.Date <=
                reservation.DateArrivee.Date)
            {
                throw new ArgumentException(
                    "La date de départ doit être après l'arrivée.");
            }

            if (reservation.NombrePersonnes < 1)
            {
                throw new ArgumentException(
                    "Nombre de personnes invalide.");
            }
        }
    }
}