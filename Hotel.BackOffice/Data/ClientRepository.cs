using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Hotel.BackOffice.Models;

namespace Hotel.BackOffice.Data
{
    public class ClientRepository
    {
        // AFFICHER LES CLIENTS

        public async Task<List<Client>> GetAllAsync()
        {
            var clients = new List<Client>();

            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"
                SELECT IdClient, UtilisateurId,
                       Nom, Prenom, Email, Telephone,
                       Adresse, Ville, Pays,
                       DateInscription, EstActif
                FROM dbo.Clients
                ORDER BY Nom, Prenom";

            using var commande = new SqlCommand(
                sql, connexion);

            using var reader =
                await commande.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                clients.Add(new Client
                {
                    IdClient = reader.GetInt32(0),

                    UtilisateurId = reader.IsDBNull(1)
                        ? null
                        : reader.GetString(1),

                    Nom = reader.GetString(2),
                    Prenom = reader.GetString(3),
                    Email = reader.GetString(4),
                    Telephone = reader.GetString(5),
                    Adresse = reader.GetString(6),
                    Ville = reader.GetString(7),
                    Pays = reader.GetString(8),
                    DateInscription = reader.GetDateTime(9),
                    EstActif = reader.GetBoolean(10)
                });
            }

            return clients;
        }

        // AJOUTER UN CLIENT

        public async Task AjouterAsync(Client client)
        {
            Valider(client);

            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"
                INSERT INTO dbo.Clients
                (
                    UtilisateurId,
                    Nom, Prenom, Email, Telephone,
                    Adresse, Ville, Pays,
                    DateInscription, EstActif
                )
                VALUES
                (
                    @UtilisateurId,
                    @Nom, @Prenom, @Email, @Telephone,
                    @Adresse, @Ville, @Pays,
                    @DateInscription, @EstActif
                )";

            using var commande = new SqlCommand(
                sql, connexion);

            AjouterParametres(commande, client);

            commande.Parameters.Add(
                "@UtilisateurId",
                SqlDbType.NVarChar, 450).Value =
                (object?)client.UtilisateurId ?? DBNull.Value;

            commande.Parameters.Add(
                "@DateInscription",
                SqlDbType.DateTime2).Value = DateTime.Now;

            await commande.ExecuteNonQueryAsync();
        }

        // MODIFIER UN CLIENT

        public async Task ModifierAsync(Client client)
        {
            Valider(client);

            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"
                UPDATE dbo.Clients
                SET Nom = @Nom,
                    Prenom = @Prenom,
                    Email = @Email,
                    Telephone = @Telephone,
                    Adresse = @Adresse,
                    Ville = @Ville,
                    Pays = @Pays,
                    EstActif = @EstActif
                WHERE IdClient = @IdClient";

            using var commande = new SqlCommand(
                sql, connexion);

            AjouterParametres(commande, client);

            commande.Parameters.Add(
                "@IdClient",
                SqlDbType.Int).Value = client.IdClient;

            await commande.ExecuteNonQueryAsync();
        }

        // DÉSACTIVER OU RÉACTIVER UN CLIENT

        public async Task ChangerStatutAsync(
            int idClient, bool estActif)
        {
            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"
                UPDATE dbo.Clients
                SET EstActif = @EstActif
                WHERE IdClient = @IdClient";

            using var commande = new SqlCommand(
                sql, connexion);

            commande.Parameters.Add(
                "@IdClient",
                SqlDbType.Int).Value = idClient;

            commande.Parameters.Add(
                "@EstActif",
                SqlDbType.Bit).Value = estActif;

            await commande.ExecuteNonQueryAsync();
        }

        // PARAMÈTRES SQL

        private void AjouterParametres(
            SqlCommand commande, Client client)
        {
            commande.Parameters.AddWithValue(
                "@Nom", client.Nom.Trim());

            commande.Parameters.AddWithValue(
                "@Prenom", client.Prenom.Trim());

            commande.Parameters.AddWithValue(
                "@Email", client.Email.Trim());

            commande.Parameters.AddWithValue(
                "@Telephone", client.Telephone.Trim());

            commande.Parameters.AddWithValue(
                "@Adresse", client.Adresse.Trim());

            commande.Parameters.AddWithValue(
                "@Ville", client.Ville.Trim());

            commande.Parameters.AddWithValue(
                "@Pays", client.Pays.Trim());

            commande.Parameters.Add(
                "@EstActif",
                SqlDbType.Bit).Value = client.EstActif;
        }

        // VALIDATION DES INFORMATIONS

        private void Valider(Client client)
        {
            if (string.IsNullOrWhiteSpace(client.Nom))
                throw new ArgumentException(
                    "Veuillez saisir le nom du client.");

            if (string.IsNullOrWhiteSpace(client.Prenom))
                throw new ArgumentException(
                    "Veuillez saisir le prénom du client.");

            if (!System.Net.Mail.MailAddress.TryCreate(
                client.Email, out _))
            {
                throw new ArgumentException(
                    "Veuillez saisir une adresse email valide.");
            }
        }
    }
}