using System;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Hotel.BackOffice.Models;

namespace Hotel.BackOffice.Services
{
    public class PdfService
    {
        private readonly QrCodeService qrCodeService = new();

        private const string Vert = "#123D32";
        private const string Dore = "#C6A66B";
        private const string Beige = "#F7F3EA";

        public PdfService()
        {
            QuestPDF.Settings.License =
                LicenseType.Community;
        }

        // BON DE RESERVATION

        public byte[] GenererBonReservation(
            Reservation reservation)
        {
            byte[] qrCode =
                qrCodeService.GenererQrCode(
                    reservation.Reference);

            int nuits =
                (reservation.DateDepart.Date -
                 reservation.DateArrivee.Date).Days;

            return Document.Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A4);

                    page.Margin(35);

                    page.DefaultTextStyle(
                        x => x.FontSize(11));

                    // EN-TETE

                    page.Header()
                        .Background(Vert)
                        .Padding(25)
                        .Column(colonne =>
                        {
                            colonne.Item()
                                .AlignCenter()
                                .Text("HOTEL MANAGEMENT")
                                .FontSize(25)
                                .Bold()
                                .FontColor(Dore);

                            colonne.Item()
                                .PaddingTop(8)
                                .AlignCenter()
                                .Text("BON DE RÉSERVATION")
                                .FontSize(17)
                                .FontColor(Colors.White);
                        });

                    // CONTENU

                    page.Content()
                        .PaddingVertical(25)
                        .Column(colonne =>
                        {
                            colonne.Spacing(12);

                            colonne.Item()
                                .Text("Référence : " +
                                      reservation.Reference)
                                .Bold()
                                .FontColor(Vert);

                            colonne.Item()
                                .Text("Statut : " +
                                      reservation.Statut)
                                .Bold();

                            colonne.Item()
                                .LineHorizontal(1)
                                .LineColor(Dore);

                            colonne.Item()
                                .Text("Informations du client")
                                .FontSize(16)
                                .Bold()
                                .FontColor(Vert);

                            colonne.Item()
                                .Text("Nom : " +
                                      reservation.NomClient);

                            colonne.Item()
                                .Text("Email : " +
                                      reservation.EmailClient);

                            colonne.Item()
                                .LineHorizontal(1)
                                .LineColor(Dore);

                            colonne.Item()
                                .Text("Détails du séjour")
                                .FontSize(16)
                                .Bold()
                                .FontColor(Vert);

                            colonne.Item()
                                .Text("Chambre : " +
                                      reservation.NumeroChambre);

                            colonne.Item()
                                .Text("Type : " +
                                      reservation.TypeChambre);

                            colonne.Item()
                                .Text("Date d'arrivée : " +
                                    reservation.DateArrivee
                                    .ToString("dd/MM/yyyy"));

                            colonne.Item()
                                .Text("Date de départ : " +
                                    reservation.DateDepart
                                    .ToString("dd/MM/yyyy"));

                            colonne.Item()
                                .Text("Nombre de nuits : " +
                                      nuits);

                            colonne.Item()
                                .Text("Nombre de personnes : " +
                                    reservation.NombrePersonnes);

                            colonne.Item()
                                .Background(Beige)
                                .Padding(15)
                                .Row(ligne =>
                                {
                                    ligne.RelativeItem()
                                        .Text("Montant total")
                                        .Bold()
                                        .FontSize(15)
                                        .FontColor(Vert);

                                    ligne.RelativeItem()
                                        .AlignRight()
                                        .Text(
                                            reservation.MontantTotal
                                            .ToString("N2") + " DH")
                                        .Bold()
                                        .FontSize(20)
                                        .FontColor(Vert);
                                });

                            colonne.Item()
                                .PaddingTop(10)
                                .AlignCenter()
                                .Width(110)
                                .Image(qrCode);

                            colonne.Item()
                                .AlignCenter()
                                .Text("QR code de la réservation")
                                .FontSize(10)
                                .FontColor(Colors.Grey.Medium);
                        });

                    // PIED DE PAGE

                    page.Footer()
                        .Column(colonne =>
                        {
                            colonne.Item()
                                .LineHorizontal(1)
                                .LineColor(Dore);

                            colonne.Item()
                                .PaddingTop(10)
                                .AlignCenter()
                                .Text("Merci pour votre confiance.")
                                .Italic()
                                .FontColor(Vert);
                        });
                });
            }).GeneratePdf();
        }

        // RECU DE PAIEMENT

        public byte[] GenererRecuPaiement(
            Paiement paiement)
        {
            return Document.Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A4);

                    page.Margin(35);

                    page.DefaultTextStyle(
                        x => x.FontSize(12));

                    page.Header()
                        .Background(Vert)
                        .Padding(25)
                        .Column(colonne =>
                        {
                            colonne.Item()
                                .AlignCenter()
                                .Text("HOTEL MANAGEMENT")
                                .FontSize(25)
                                .Bold()
                                .FontColor(Dore);

                            colonne.Item()
                                .PaddingTop(8)
                                .AlignCenter()
                                .Text("REÇU DE PAIEMENT")
                                .FontSize(17)
                                .FontColor(Colors.White);
                        });

                    page.Content()
                        .PaddingVertical(30)
                        .Column(colonne =>
                        {
                            colonne.Spacing(15);

                            colonne.Item()
                                .Text("Référence du paiement : " +
                                      paiement.Reference)
                                .Bold();

                            colonne.Item()
                                .Text("Réservation : " +
                                    paiement.ReferenceReservation);

                            colonne.Item()
                                .Text("Client : " +
                                      paiement.NomClient);

                            colonne.Item()
                                .Text("Date du paiement : " +
                                    paiement.DatePaiement
                                    .ToString("dd/MM/yyyy HH:mm"));

                            colonne.Item()
                                .Text("Mode de paiement : " +
                                      paiement.ModePaiement);

                            colonne.Item()
                                .Text("Statut : " +
                                      paiement.Statut);

                            colonne.Item()
                                .LineHorizontal(1)
                                .LineColor(Dore);

                            colonne.Item()
                                .Background(Beige)
                                .Padding(20)
                                .Column(total =>
                                {
                                    total.Item()
                                        .AlignCenter()
                                        .Text("MONTANT PAYÉ")
                                        .Bold()
                                        .FontColor(Vert);

                                    total.Item()
                                        .PaddingTop(10)
                                        .AlignCenter()
                                        .Text(
                                            paiement.Montant
                                            .ToString("N2") + " DH")
                                        .FontSize(28)
                                        .Bold()
                                        .FontColor(Vert);
                                });
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text("Merci pour votre confiance.")
                        .Italic()
                        .FontColor(Vert);
                });
            }).GeneratePdf();
        }
    }
}