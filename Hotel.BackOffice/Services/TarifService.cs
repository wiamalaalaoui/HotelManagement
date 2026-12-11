using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Hotel.BackOffice.Data;
using Hotel.BackOffice.Models;

namespace Hotel.BackOffice.Services
{
    public class TarifService
    {
        public async Task<decimal> CalculerMontantAsync(
            Chambre chambre,
            DateTime dateArrivee,
            DateTime dateDepart)
        {
            using var connexion =
                new SqlConnection(
                    DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            return await CalculerMontantAsync(
                chambre,
                dateArrivee,
                dateDepart,
                connexion);
        }

        public async Task<decimal> CalculerMontantAsync(
            Chambre chambre,
            DateTime dateArrivee,
            DateTime dateDepart,
            SqlConnection connexion,
            SqlTransaction? transaction = null)
        {
            dateArrivee = dateArrivee.Date;
            dateDepart = dateDepart.Date;

            if (dateDepart <= dateArrivee)
            {
                throw new ArgumentException(
                    "Les dates du séjour sont invalides.");
            }

            int nombreNuits =
                (dateDepart - dateArrivee).Days;

            if (chambre.IdTypeChambre == null)
            {
                return chambre.PrixParNuit * nombreNuits;
            }

            var tarifs = new List<Tarif>();

            string sql = @"
                SELECT IdTarif,
                       IdTypeChambre,
                       PrixParNuit,
                       DateDebut,
                       DateFin
                FROM dbo.Tarifs
                WHERE IdTypeChambre = @IdType
                  AND CAST(DateDebut AS date) < @Depart
                  AND CAST(DateFin AS date) >= @Arrivee
                ORDER BY DateDebut DESC, IdTarif DESC;";

            using var commande =
                new SqlCommand(sql, connexion, transaction);

            commande.Parameters.Add(
                "@IdType",
                SqlDbType.Int).Value =
                chambre.IdTypeChambre.Value;

            commande.Parameters.Add(
                "@Arrivee",
                SqlDbType.Date).Value = dateArrivee;

            commande.Parameters.Add(
                "@Depart",
                SqlDbType.Date).Value = dateDepart;

            using (var lecteur =
                await commande.ExecuteReaderAsync())
            {
                while (await lecteur.ReadAsync())
                {
                    tarifs.Add(new Tarif
                    {
                        IdTarif = lecteur.GetInt32(0),

                        IdTypeChambre = lecteur.GetInt32(1),

                        PrixParNuit = lecteur.GetDecimal(2),

                        DateDebut = lecteur.GetDateTime(3),

                        DateFin = lecteur.GetDateTime(4)
                    });
                }
            }

            decimal montantTotal = 0;

            for (DateTime date = dateArrivee;
                 date < dateDepart;
                 date = date.AddDays(1))
            {
                var tarif = tarifs.FirstOrDefault(t =>
                    t.DateDebut.Date <= date &&
                    t.DateFin.Date >= date);

                montantTotal += tarif?.PrixParNuit
                    ?? chambre.PrixParNuit;
            }

            return montantTotal;
        }
    }
}