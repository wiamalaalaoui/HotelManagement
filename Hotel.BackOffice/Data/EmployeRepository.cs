using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Hotel.BackOffice.Models;

namespace Hotel.BackOffice.Data
{
    public class EmployeRepository
    {
        // AFFICHER LES EMPLOYÉS

        public async Task<List<Employe>> GetAllAsync()
        {
            var employes = new List<Employe>();

            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"
                SELECT IdEmploye, UtilisateurId,
                       Nom, Prenom, Email, Telephone,
                       Poste, DateEmbauche, EstActif
                FROM dbo.Employes
                ORDER BY Nom, Prenom";

            using var commande = new SqlCommand(
                sql, connexion);

            using var reader =
                await commande.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                employes.Add(new Employe
                {
                    IdEmploye = reader.GetInt32(0),

                    UtilisateurId = reader.IsDBNull(1)
                        ? ""
                        : reader.GetString(1),

                    Nom = reader.GetString(2),

                    Prenom = reader.GetString(3),

                    Email = reader.GetString(4),

                    Telephone = reader.GetString(5),

                    Poste = reader.GetString(6),

                    DateEmbauche = reader.GetDateTime(7),

                    EstActif = reader.GetBoolean(8)
                });
            }

            return employes;
        }

        // AJOUTER UN EMPLOYÉ

        public async Task AjouterAsync(Employe employe)
        {
            Valider(employe);

            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"
                INSERT INTO dbo.Employes
                (
                    UtilisateurId,
                    Nom, Prenom, Email, Telephone,
                    Poste, DateEmbauche, EstActif
                )
                VALUES
                (
                    @UtilisateurId,
                    @Nom, @Prenom, @Email, @Telephone,
                    @Poste, @DateEmbauche, @EstActif
                )";

            using var commande = new SqlCommand(
                sql, connexion);

            AjouterParametres(commande, employe);

            commande.Parameters.AddWithValue(
                "@UtilisateurId", employe.UtilisateurId);

            await commande.ExecuteNonQueryAsync();
        }

        // MODIFIER UN EMPLOYÉ

        public async Task ModifierAsync(Employe employe)
        {
            Valider(employe);

            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"
                UPDATE dbo.Employes
                SET Nom = @Nom,
                    Prenom = @Prenom,
                    Email = @Email,
                    Telephone = @Telephone,
                    Poste = @Poste,
                    DateEmbauche = @DateEmbauche,
                    EstActif = @EstActif
                WHERE IdEmploye = @IdEmploye";

            using var commande = new SqlCommand(
                sql, connexion);

            AjouterParametres(commande, employe);

            commande.Parameters.Add(
                "@IdEmploye",
                SqlDbType.Int).Value = employe.IdEmploye;

            await commande.ExecuteNonQueryAsync();
        }

        // ACTIVER OU DÉSACTIVER UN EMPLOYÉ

        public async Task ChangerStatutAsync(
            int idEmploye, bool estActif)
        {
            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"
                UPDATE dbo.Employes
                SET EstActif = @EstActif
                WHERE IdEmploye = @IdEmploye";

            using var commande = new SqlCommand(
                sql, connexion);

            commande.Parameters.Add(
                "@IdEmploye",
                SqlDbType.Int).Value = idEmploye;

            commande.Parameters.Add(
                "@EstActif",
                SqlDbType.Bit).Value = estActif;

            await commande.ExecuteNonQueryAsync();
        }

        // PARAMÈTRES SQL

        private void AjouterParametres(
            SqlCommand commande, Employe employe)
        {
            commande.Parameters.AddWithValue(
                "@Nom", employe.Nom.Trim());

            commande.Parameters.AddWithValue(
                "@Prenom", employe.Prenom.Trim());

            commande.Parameters.AddWithValue(
                "@Email", employe.Email.Trim());

            commande.Parameters.AddWithValue(
                "@Telephone", employe.Telephone.Trim());

            commande.Parameters.AddWithValue(
                "@Poste", employe.Poste.Trim());

            commande.Parameters.Add(
                "@DateEmbauche",
                SqlDbType.DateTime2).Value =
                employe.DateEmbauche;

            commande.Parameters.Add(
                "@EstActif",
                SqlDbType.Bit).Value = employe.EstActif;
        }

        // VALIDATION

        private void Valider(Employe employe)
        {
            if (string.IsNullOrWhiteSpace(employe.Nom))
                throw new ArgumentException(
                    "Veuillez saisir le nom.");

            if (string.IsNullOrWhiteSpace(employe.Prenom))
                throw new ArgumentException(
                    "Veuillez saisir le prénom.");

            if (!System.Net.Mail.MailAddress.TryCreate(
                employe.Email, out _))
            {
                throw new ArgumentException(
                    "Veuillez saisir un email valide.");
            }

            if (string.IsNullOrWhiteSpace(employe.Poste))
                throw new ArgumentException(
                    "Veuillez sélectionner un poste.");
        }
    }
}