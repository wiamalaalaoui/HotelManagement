using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Hotel.BackOffice.Models;

namespace Hotel.BackOffice.Data
{
    public class DisponibiliteRepository
    {
        public async Task<List<Chambre>> RechercherAsync(
            DateTime dateArrivee,
            DateTime dateDepart,
            int nombrePersonnes)
        {
            if (dateDepart.Date <= dateArrivee.Date)
            {
                throw new ArgumentException(
                    "La date de départ doit être après la date d'arrivée.");
            }

            if (nombrePersonnes <= 0)
            {
                throw new ArgumentException(
                    "Le nombre de personnes doit être positif.");
            }

            var chambres = new List<Chambre>();

            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"
                SELECT
                    c.IdChambre,
                    c.Numero,
                    c.Etage,
                    c.Capacite,
                    c.Description,
                    c.Statut,
                    c.TypeChambre,
                    c.PrixParNuit,
                    c.ImageUrl,
                    c.IdTypeChambre
                FROM dbo.Chambres c

                WHERE c.Statut = N'Disponible'

                AND c.Capacite >= @NombrePersonnes

                AND NOT EXISTS
                (
                    SELECT 1
                    FROM dbo.Reservations r

                    WHERE r.IdChambre = c.IdChambre

                    AND r.Statut IN
                    (
                        N'En attente',
                        N'Confirmée'
                    )

                    AND r.DateArrivee < @DateDepart

                    AND r.DateDepart > @DateArrivee
                )

                ORDER BY c.PrixParNuit, c.Numero";

            using var commande = new SqlCommand(
                sql, connexion);

            commande.Parameters.Add(
                "@DateArrivee",
                SqlDbType.DateTime2).Value =
                dateArrivee.Date;

            commande.Parameters.Add(
                "@DateDepart",
                SqlDbType.DateTime2).Value =
                dateDepart.Date;

            commande.Parameters.Add(
                "@NombrePersonnes",
                SqlDbType.Int).Value =
                nombrePersonnes;

            using var reader =
                await commande.ExecuteReaderAsync();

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
                        ? null
                        : reader.GetInt32(9)
                });
            }

            return chambres;
        }
    }
}