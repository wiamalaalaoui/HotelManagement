using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Controls;

namespace Hotel.BackOffice.Services
{
    public class Pagination<T>
    {
        private readonly DataGrid _grid;
        private readonly TextBlock _texte;
        private readonly Button _precedent;
        private readonly Button _suivant;

        private List<T> _donnees = new();

        private readonly int _taillePage = 10;

        private int _page = 1;
        private int _totalPages = 1;

        private string _colonne = "";

        private ListSortDirection _direction =
            ListSortDirection.Ascending;

        public Pagination(
            DataGrid grid,
            TextBlock texte,
            Button precedent,
            Button suivant)
        {
            _grid = grid;
            _texte = texte;
            _precedent = precedent;
            _suivant = suivant;

            _precedent.Click += (s, e) =>
            {
                if (_page > 1)
                {
                    _page--;
                    Afficher();
                }
            };

            _suivant.Click += (s, e) =>
            {
                if (_page < _totalPages)
                {
                    _page++;
                    Afficher();
                }
            };

            _grid.Sorting += Trier;
        }

        public void Charger(
            IEnumerable<T> donnees,
            bool premierePage = true)
        {
            _donnees = donnees.ToList();

            if (premierePage)
                _page = 1;

            AppliquerTri();

            Afficher();
        }

        private void Trier(
            object sender,
            DataGridSortingEventArgs e)
        {
            e.Handled = true;

            string colonne = e.Column.SortMemberPath;

            if (string.IsNullOrWhiteSpace(colonne))
                return;

            if (typeof(T).GetProperty(colonne) == null)
                return;

            if (_colonne == colonne)
            {
                _direction =
                    _direction == ListSortDirection.Ascending
                    ? ListSortDirection.Descending
                    : ListSortDirection.Ascending;
            }
            else
            {
                _colonne = colonne;

                _direction = ListSortDirection.Ascending;
            }

            _page = 1;

            AppliquerTri();

            Afficher();
        }

        private void AppliquerTri()
        {
            if (string.IsNullOrWhiteSpace(_colonne))
                return;

            var propriete =
                typeof(T).GetProperty(_colonne);

            if (propriete == null)
                return;

            _donnees =
                _direction == ListSortDirection.Ascending

                ? _donnees.OrderBy(
                    x => propriete.GetValue(x)).ToList()

                : _donnees.OrderByDescending(
                    x => propriete.GetValue(x)).ToList();
        }

        private void Afficher()
        {
            int total = _donnees.Count;

            _totalPages = Math.Max(
                1,
                (int)Math.Ceiling(
                    total / (double)_taillePage));

            _page = Math.Clamp(
                _page, 1, _totalPages);

            _grid.ItemsSource = _donnees
                .Skip((_page - 1) * _taillePage)
                .Take(_taillePage)
                .ToList();

            _grid.SelectedItem = null;

            int debut = total == 0
                ? 0
                : (_page - 1) * _taillePage + 1;

            int fin = Math.Min(
                _page * _taillePage, total);

            _texte.Text =
                $"Page {_page} sur {_totalPages}" +
                $" — {debut} à {fin} sur {total}";

            _precedent.IsEnabled = _page > 1;

            _suivant.IsEnabled = _page < _totalPages;

            foreach (var colonne in _grid.Columns)
            {
                colonne.SortDirection =
                    colonne.SortMemberPath == _colonne
                    ? _direction
                    : null;
            }
        }
    }
}