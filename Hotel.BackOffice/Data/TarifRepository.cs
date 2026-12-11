using Microsoft.Data.SqlClient;
using Hotel.BackOffice.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Hotel.BackOffice.Data
{
    public class TarifRepository
    {
        public async Task<List<Tarif>> GetAllAsync()
        {
            var tarifs = new List<Tarif>();

            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"SELECT t.IdTarif,
                                  t.IdTypeChambre,
                                  tc.Nom,
                                  t.PrixParNuit,
                                  t.DateDebut,
                                  t.DateFin
                           FROM dbo.Tarifs t
                           INNER JOIN dbo.TypesChambres tc
                           ON t.IdTypeChambre = tc.IdTypeChambre
                           ORDER BY t.DateDebut DESC";

            using var commande = new SqlCommand(sql, connexion);
            using var reader = await commande.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                tarifs.Add(new Tarif
                {
                    IdTarif = reader.GetInt32(0),
                    IdTypeChambre = reader.GetInt32(1),
                    NomType = reader.GetString(2),
                    PrixParNuit = reader.GetDecimal(3),
                    DateDebut = reader.GetDateTime(4),
                    DateFin = reader.GetDateTime(5)
                });
            }

            return tarifs;
        }

        public async Task AjouterAsync(Tarif tarif)
        {
            Valider(tarif);

            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"
                IF EXISTS
                (
                    SELECT 1 FROM dbo.Tarifs
                    WHERE IdTypeChambre = @IdTypeChambre
                    AND DateDebut <= @DateFin
                    AND DateFin >= @DateDebut
                )
                    THROW 50001, 'Un tarif existe déjà pour cette période.', 1;

                INSERT INTO dbo.Tarifs
                (IdTypeChambre, PrixParNuit, DateDebut, DateFin)
                VALUES
                (@IdTypeChambre, @PrixParNuit, @DateDebut, @DateFin)";

            using var commande = new SqlCommand(sql, connexion);

            AjouterParametres(commande, tarif);

            await commande.ExecuteNonQueryAsync();
        }

        public async Task ModifierAsync(Tarif tarif)
        {
            Valider(tarif);

            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"
                IF EXISTS
                (
                    SELECT 1 FROM dbo.Tarifs
                    WHERE IdTypeChambre = @IdTypeChambre
                    AND IdTarif <> @IdTarif
                    AND DateDebut <= @DateFin
                    AND DateFin >= @DateDebut
                )
                    THROW 50001, 'Un tarif existe déjà pour cette période.', 1;

                UPDATE dbo.Tarifs
                SET IdTypeChambre = @IdTypeChambre,
                    PrixParNuit = @PrixParNuit,
                    DateDebut = @DateDebut,
                    DateFin = @DateFin
                WHERE IdTarif = @IdTarif";

            using var commande = new SqlCommand(sql, connexion);

            AjouterParametres(commande, tarif);

            commande.Parameters.AddWithValue("@IdTarif", tarif.IdTarif);

            await commande.ExecuteNonQueryAsync();
        }

        public async Task SupprimerAsync(int id)
        {
            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"DELETE FROM dbo.Tarifs
                           WHERE IdTarif = @Id";

            using var commande = new SqlCommand(sql, connexion);

            commande.Parameters.AddWithValue("@Id", id);

            await commande.ExecuteNonQueryAsync();
        }

        private void AjouterParametres(
            SqlCommand commande, Tarif tarif)
        {
            commande.Parameters.AddWithValue(
                "@IdTypeChambre", tarif.IdTypeChambre);

            var prix = commande.Parameters.Add(
                "@PrixParNuit", SqlDbType.Decimal);

            prix.Precision = 18;
            prix.Scale = 2;
            prix.Value = tarif.PrixParNuit;

            commande.Parameters.Add(
                "@DateDebut", SqlDbType.DateTime2).Value =
                tarif.DateDebut.Date;

            commande.Parameters.Add(
                "@DateFin", SqlDbType.DateTime2).Value =
                tarif.DateFin.Date;
        }

        private void Valider(Tarif tarif)
        {
            if (tarif.IdTypeChambre <= 0)
                throw new ArgumentException(
                    "Veuillez sélectionner un type de chambre.");

            if (tarif.PrixParNuit <= 0)
                throw new ArgumentException(
                    "Le prix doit être supérieur à zéro.");

            if (tarif.DateFin.Date < tarif.DateDebut.Date)
                throw new ArgumentException(
                    "La date de fin doit être supérieure ou égale à la date de début.");
        }
    }
}