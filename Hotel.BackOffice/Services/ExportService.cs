using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using ClosedXML.Excel;
using CsvHelper;
using CsvHelper.Configuration;

namespace Hotel.BackOffice.Services
{
    public class ExportService
    {
        // Protection contre les formules Excel

        private string SecuriserValeur(string valeur)
        {
            valeur ??= "";

            string texte = valeur.TrimStart();

            if (texte.StartsWith("=") ||
                texte.StartsWith("+") ||
                texte.StartsWith("-") ||
                texte.StartsWith("@") ||
                valeur.StartsWith("\t") ||
                valeur.StartsWith("\r"))
            {
                return "'" + valeur;
            }

            return valeur;
        }

        // EXPORT EXCEL

        public void ExporterExcel(
            string chemin,
            string nomFeuille,
            string[] colonnes,
            List<string[]> lignes)
        {
            using var workbook = new XLWorkbook();

            var feuille =
                workbook.Worksheets.Add(nomFeuille);

            // En-têtes

            for (int i = 0; i < colonnes.Length; i++)
            {
                feuille.Cell(1, i + 1).Value =
                    colonnes[i];
            }

            var entete = feuille.Range(
                1, 1, 1, colonnes.Length);

            entete.Style.Font.Bold = true;

            entete.Style.Font.FontColor =
                XLColor.White;

            entete.Style.Fill.BackgroundColor =
                XLColor.FromHtml("#123D32");

            // Données

            for (int i = 0; i < lignes.Count; i++)
            {
                for (int j = 0;
                     j < lignes[i].Length; j++)
                {
                    feuille.Cell(i + 2, j + 1).Value =
                        lignes[i][j] ?? "";
                }
            }

            feuille.Columns().AdjustToContents();

            feuille.SheetView.FreezeRows(1);

            feuille.Range(
                1, 1,
                lignes.Count + 1,
                colonnes.Length).SetAutoFilter();

            workbook.SaveAs(chemin);
        }

        // EXPORT CSV

        public void ExporterCsv(
            string chemin,
            string[] colonnes,
            List<string[]> lignes)
        {
            var configuration =
                new CsvConfiguration(
                    CultureInfo.GetCultureInfo("fr-FR"))
                {
                    Delimiter = ";"
                };

            using var writer = new StreamWriter(
                chemin,
                false,
                new UTF8Encoding(true));

            using var csv = new CsvWriter(
                writer, configuration);

            foreach (var colonne in colonnes)
            {
                csv.WriteField(
                    SecuriserValeur(colonne));
            }

            csv.NextRecord();

            foreach (var ligne in lignes)
            {
                foreach (var valeur in ligne)
                {
                    csv.WriteField(
                        SecuriserValeur(valeur));
                }

                csv.NextRecord();
            }
        }
    }
}