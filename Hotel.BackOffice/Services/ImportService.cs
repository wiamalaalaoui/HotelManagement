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
    public class ImportService
    {
        // IMPORT EXCEL

        public List<Dictionary<string, string>>
            ImporterExcel(string chemin)
        {
            var resultat =
                new List<Dictionary<string, string>>();

            using var workbook =
                new XLWorkbook(chemin);

            var feuille = workbook.Worksheet(1);

            var derniereLigne =
                feuille.LastRowUsed();

            var derniereColonne =
                feuille.LastColumnUsed();

            if (derniereLigne == null ||
                derniereColonne == null)
            {
                return resultat;
            }

            int nombreLignes =
                derniereLigne.RowNumber();

            int nombreColonnes =
                derniereColonne.ColumnNumber();

            var entetes = new List<string>();

            for (int i = 1; i <= nombreColonnes; i++)
            {
                string entete =
                    feuille.Cell(1, i)
                    .GetString().Trim();

                if (string.IsNullOrWhiteSpace(entete))
                {
                    throw new Exception(
                        "Une colonne ne possède pas de titre.");
                }

                if (entetes.Exists(e =>
                    string.Equals(e, entete,
                    StringComparison.OrdinalIgnoreCase)))
                {
                    throw new Exception(
                        "Colonne en double : " + entete);
                }

                entetes.Add(entete);
            }

            for (int i = 2; i <= nombreLignes; i++)
            {
                var ligne =
                    new Dictionary<string, string>(
                        StringComparer.OrdinalIgnoreCase);

                bool ligneVide = true;

                for (int j = 1; j <= nombreColonnes; j++)
                {
                    var cellule = feuille.Cell(i, j);

                    if (cellule.HasFormula)
                    {
                        throw new Exception(
                            "Formule interdite à la ligne " + i);
                    }

                    string valeur =
                        cellule.GetFormattedString(
                            CultureInfo.GetCultureInfo("fr-FR"))
                        .Trim();

                    ligne[entetes[j - 1]] = valeur;

                    if (!string.IsNullOrWhiteSpace(valeur))
                    {
                        ligneVide = false;
                    }
                }

                if (!ligneVide)
                {
                    resultat.Add(ligne);
                }
            }

            return resultat;
        }

        // IMPORT CSV

        public List<Dictionary<string, string>>
            ImporterCsv(string chemin)
        {
            var resultat =
                new List<Dictionary<string, string>>();

            var configuration =
                new CsvConfiguration(
                    CultureInfo.GetCultureInfo("fr-FR"))
                {
                    Delimiter = ";",
                    HasHeaderRecord = true,
                    IgnoreBlankLines = true,
                    DetectColumnCountChanges = true
                };

            using var reader = new StreamReader(
                chemin, Encoding.UTF8);

            using var csv = new CsvReader(
                reader, configuration);

            if (!csv.Read())
            {
                return resultat;
            }

            csv.ReadHeader();

            var entetes = csv.HeaderRecord;

            if (entetes == null)
            {
                return resultat;
            }

            var noms = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            foreach (var entete in entetes)
            {
                if (string.IsNullOrWhiteSpace(entete) ||
                    !noms.Add(entete.Trim()))
                {
                    throw new Exception(
                        "En-tête vide ou en double.");
                }
            }

            while (csv.Read())
            {
                var ligne =
                    new Dictionary<string, string>(
                        StringComparer.OrdinalIgnoreCase);

                for (int i = 0; i < entetes.Length; i++)
                {
                    ligne[entetes[i].Trim()] =
                        csv.GetField(i)?.Trim() ?? "";
                }

                resultat.Add(ligne);
            }

            return resultat;
        }
    }
}