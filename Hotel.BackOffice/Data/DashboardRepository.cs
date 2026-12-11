using System;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Hotel.BackOffice.Models;

namespace Hotel.BackOffice.Data
{
    public class DashboardRepository
    {
        public async Task<Dashboard> GetStatistiquesAsync()
        {
            var dashboard = new Dashboard();

            using var connexion =
                new SqlConnection(
                    DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();

            string sql = @"

                DECLARE @AujourdHui DATE =
                    CAST(GETDATE() AS DATE);

                DECLARE @DebutMois DATE =
                    DATEFROMPARTS(
                        YEAR(GETDATE()),
                        MONTH(GETDATE()),
                        1);

                SELECT

                -- CHAMBRES

                (SELECT COUNT(*)
                 FROM dbo.Chambres)
                 AS NombreChambres,

                (SELECT COUNT(*)
                 FROM dbo.Chambres c
                 WHERE c.Statut = N'Disponible'
                 AND NOT EXISTS
                 (
                     SELECT 1
                     FROM dbo.Reservations r
                     WHERE r.IdChambre = c.IdChambre
                     AND r.Statut IN
                         (N'Confirmée', N'En attente')
                     AND r.DateArrivee < DATEADD(
                         DAY, 1, @AujourdHui)
                     AND r.DateDepart > @AujourdHui
                 ))
                 AS ChambresDisponibles,

                (SELECT COUNT(DISTINCT r.IdChambre)
                 FROM dbo.Reservations r
                 INNER JOIN dbo.Chambres c
                     ON r.IdChambre = c.IdChambre
                 WHERE r.Statut = N'Confirmée'
                 AND r.DateArrivee < DATEADD(
                     DAY, 1, @AujourdHui)
                 AND r.DateDepart > @AujourdHui)
                 AS ChambresOccupees,

                (SELECT COUNT(*)
                 FROM dbo.Chambres
                 WHERE Statut = N'Maintenance')
                 AS ChambresMaintenance,

                -- RESERVATIONS

                (SELECT COUNT(*)
                 FROM dbo.Reservations)
                 AS NombreReservations,

                (SELECT COUNT(*)
                 FROM dbo.Reservations
                 WHERE Statut = N'En attente')
                 AS ReservationsEnAttente,

                (SELECT COUNT(*)
                 FROM dbo.Reservations
                 WHERE Statut = N'Confirmée')
                 AS ReservationsConfirmees,

                (SELECT COUNT(*)
                 FROM dbo.Reservations
                 WHERE Statut = N'Annulée')
                 AS ReservationsAnnulees,

                -- CLIENTS ET EMPLOYES

                (SELECT COUNT(*)
                 FROM dbo.Clients)
                 AS NombreClients,

                (SELECT COUNT(*)
                 FROM dbo.Employes
                 WHERE EstActif = 1)
                 AS NombreEmployes,

                -- REVENUS

                (SELECT COALESCE(SUM(Montant), 0)
                 FROM dbo.Paiements
                 WHERE Statut = N'Validé')
                 AS RevenusTotal,

                (SELECT COALESCE(SUM(Montant), 0)
                 FROM dbo.Paiements
                 WHERE Statut = N'Validé'
                 AND DatePaiement >= @DebutMois
                 AND DatePaiement <
                     DATEADD(MONTH, 1, @DebutMois))
                 AS RevenusMois,

                -- ARRIVEES ET DEPARTS

                (SELECT COUNT(*)
                 FROM dbo.Reservations
                 WHERE Statut = N'Confirmée'
                 AND CAST(DateArrivee AS DATE)
                     = @AujourdHui)
                 AS ArriveesAujourdhui,

                (SELECT COUNT(*)
                 FROM dbo.Reservations
                 WHERE Statut = N'Confirmée'
                 AND CAST(DateDepart AS DATE)
                     = @AujourdHui)
                 AS DepartsAujourdhui,

                -- ALERTES

                (SELECT COUNT(*)
                 FROM dbo.Alertes
                 WHERE EstLue = 0)
                 AS AlertesNonLues;
            ";

            using var commande =
                new SqlCommand(sql, connexion);

            using var lecteur =
                await commande.ExecuteReaderAsync();

            if (await lecteur.ReadAsync())
            {
                dashboard.NombreChambres =
                    lecteur.GetInt32(0);

                dashboard.ChambresDisponibles =
                    lecteur.GetInt32(1);

                dashboard.ChambresOccupees =
                    lecteur.GetInt32(2);

                dashboard.ChambresMaintenance =
                    lecteur.GetInt32(3);

                dashboard.NombreReservations =
                    lecteur.GetInt32(4);

                dashboard.ReservationsEnAttente =
                    lecteur.GetInt32(5);

                dashboard.ReservationsConfirmees =
                    lecteur.GetInt32(6);

                dashboard.ReservationsAnnulees =
                    lecteur.GetInt32(7);

                dashboard.NombreClients =
                    lecteur.GetInt32(8);

                dashboard.NombreEmployes =
                    lecteur.GetInt32(9);

                dashboard.RevenusTotal =
                    lecteur.GetDecimal(10);

                dashboard.RevenusMois =
                    lecteur.GetDecimal(11);

                dashboard.ArriveesAujourdhui =
                    lecteur.GetInt32(12);

                dashboard.DepartsAujourdhui =
                    lecteur.GetInt32(13);

                dashboard.AlertesNonLues =
                    lecteur.GetInt32(14);
            }

            // CALCUL DU TAUX D'OCCUPATION

            dashboard.TauxOccupation =
                dashboard.NombreChambres > 0

                ? Math.Round(
                    (double)dashboard.ChambresOccupees /
                    dashboard.NombreChambres * 100,
                    2)

                : 0;

            return dashboard;
        }
    }
}