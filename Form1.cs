using System;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace MoneySpeakLite
{
    public partial class Form1 : Form
    {
        private readonly GlossaryService _glossaryService;

        // Search tab binding
        private readonly BindingList<FinanceTerm> _searchBindingList;
        private readonly BindingSource _searchBindingSource;

        // Glossary tab binding (all terms)
        private readonly BindingList<FinanceTerm> _glossaryBindingList;
        private readonly BindingSource _glossaryBindingSource;

        // Favorites tab binding (favorites only)
        private readonly BindingList<FinanceTerm> _favoritesBindingList;
        private readonly BindingSource _favoritesBindingSource;

        public Form1()
        {
            InitializeComponent();

            _glossaryService = new GlossaryService();

            _searchBindingList = new BindingList<FinanceTerm>();
            _searchBindingSource = new BindingSource { DataSource = _searchBindingList };

            _glossaryBindingList = new BindingList<FinanceTerm>();
            _glossaryBindingSource = new BindingSource { DataSource = _glossaryBindingList };

            _favoritesBindingList = new BindingList<FinanceTerm>();
            _favoritesBindingSource = new BindingSource { DataSource = _favoritesBindingList };

            SetupSearchGrid();
            SetupGlossaryGrid();
            SetupFavoritesGrid();
            LoadCategories();
            WireUpEvents();

            ApplyFilters();        // fills Search grid
            RefreshGlossaryView(); // fills Glossary grid
            RefreshFavoritesView(); // fills Favorites grid
        }

        // ----------------- GRID SETUP -----------------

        private void SetupSearchGrid()
        {
            dgvTerms.AutoGenerateColumns = false;
            dgvTerms.Columns.Clear();

            dgvTerms.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Term",
                HeaderText = "Term",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvTerms.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Category",
                HeaderText = "Category",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvTerms.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "IsFavorite",
                HeaderText = "★",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvTerms.DataSource = _searchBindingSource;
        }

        private void SetupGlossaryGrid()
        {
            dgvGlossary.AutoGenerateColumns = false;
            dgvGlossary.Columns.Clear();

            dgvGlossary.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Term",
                HeaderText = "Term",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvGlossary.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Category",
                HeaderText = "Category",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvGlossary.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "IsFavorite",
                HeaderText = "★",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvGlossary.DataSource = _glossaryBindingSource;
        }

        private void SetupFavoritesGrid()
        {
            dgvFavorites.AutoGenerateColumns = false;
            dgvFavorites.Columns.Clear();

            dgvFavorites.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Term",
                HeaderText = "Term",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvFavorites.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Category",
                HeaderText = "Category",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvFavorites.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "IsFavorite",
                HeaderText = "★",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvFavorites.DataSource = _favoritesBindingSource;
        }

        // ----------------- CATEGORY + EVENTS -----------------

        private void LoadCategories()
        {
            cboCategory.Items.Clear();
            cboCategory.Items.Add("All");
            foreach (var cat in _glossaryService.GetCategories())
            {
                cboCategory.Items.Add(cat);
            }
            cboCategory.SelectedIndex = 0;
        }

        private void WireUpEvents()
        {
            txtSearch.TextChanged += (_, __) => ApplyFilters();
            cboCategory.SelectedIndexChanged += (_, __) => ApplyFilters();
            chkSearchFavoritesOnly.CheckedChanged += (_, __) => ApplyFilters();

            // row selection in any grid updates details/notes
            dgvTerms.SelectionChanged += (_, __) => ShowSelectedFromGrid(dgvTerms);
            dgvGlossary.SelectionChanged += (_, __) => ShowSelectedFromGrid(dgvGlossary);
            dgvFavorites.SelectionChanged += (_, __) => ShowSelectedFromGrid(dgvFavorites);

            btnAddFavorite.Click += (_, __) => SetFavorite(true);
            btnRemoveFavorite.Click += (_, __) => SetFavorite(false);
            btnSaveNotes.Click += (_, __) => SaveNotesForCurrentSelection();
            btnExportGlossary.Click += (_, __) => ExportGlossaryReport();
        }

        // ----------------- VIEW REFRESH -----------------

        private void ApplyFilters()
        {
            string query = txtSearch.Text;
            string category = cboCategory.SelectedItem?.ToString() ?? "All";
            bool favoritesOnly = chkSearchFavoritesOnly.Checked;

            var filtered = _glossaryService.Search(query, category, favoritesOnly).ToList();

            _searchBindingList.Clear();
            foreach (var term in filtered)
            {
                _searchBindingList.Add(term);
            }

            if (_searchBindingList.Count > 0)
                dgvTerms.Rows[0].Selected = true;

            ShowSelectedFromGrid(dgvTerms);
        }

        private void RefreshGlossaryView()
        {
            var allTerms = _glossaryService.Terms.OrderBy(t => t.Term).ToList();

            _glossaryBindingList.Clear();
            foreach (var term in allTerms)
            {
                _glossaryBindingList.Add(term);
            }
        }

        private void RefreshFavoritesView()
        {
            var favorites = _glossaryService.Terms
                .Where(t => t.IsFavorite)
                .OrderBy(t => t.Term)
                .ToList();

            _favoritesBindingList.Clear();
            foreach (var term in favorites)
            {
                _favoritesBindingList.Add(term);
            }
        }

        // ----------------- SELECTION & DETAILS -----------------

        private FinanceTerm? GetSelectedFromGrid(DataGridView grid)
        {
            if (grid.CurrentRow?.DataBoundItem is FinanceTerm term)
                return term;
            return null;
        }

        private void ShowSelectedFromGrid(DataGridView grid)
        {
            var term = GetSelectedFromGrid(grid);
            ShowTermDetails(term);
        }

        private void ShowTermDetails(FinanceTerm? term)
        {
            if (term == null)
            {
                rtbDetails.Clear();
                rtbNotes.Clear();
                return;
            }

            var sb = new StringBuilder();
            sb.AppendLine(term.Term);
            sb.AppendLine();
            sb.AppendLine("Category: " + term.Category);
            sb.AppendLine();
            sb.AppendLine("Definition:");
            sb.AppendLine(term.Definition);
            sb.AppendLine();
            sb.AppendLine("Example:");
            sb.AppendLine(term.Example);

            rtbDetails.Text = sb.ToString();
            rtbNotes.Text = term.Notes ?? string.Empty;
        }

        private FinanceTerm? GetCurrentlySelectedTerm()
        {
            // prefer active tab grid
            if (tabMain.SelectedTab == tabSearch)
                return GetSelectedFromGrid(dgvTerms);
            if (tabMain.SelectedTab == tabGlossary)
                return GetSelectedFromGrid(dgvGlossary);
            if (tabMain.SelectedTab == tabFavorites)
                return GetSelectedFromGrid(dgvFavorites);

            return null;
        }

        // ----------------- FAVORITES & NOTES -----------------

        private void SetFavorite(bool isFavorite)
        {
            var term = GetCurrentlySelectedTerm();
            if (term == null) return;

            term.IsFavorite = isFavorite;
            _glossaryService.Save();

            // refresh all views because favorites changed
            ApplyFilters();
            RefreshGlossaryView();
            RefreshFavoritesView();
        }

        private void SaveNotesForCurrentSelection()
        {
            var term = GetCurrentlySelectedTerm();
            if (term == null) return;

            term.Notes = rtbNotes.Text;
            _glossaryService.Save();

            MessageBox.Show($"Notes saved for \"{term.Term}\".",
                "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ----------------- EXPORT REPORT -----------------

        private void ExportGlossaryReport()
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                FileName = "MyFinanceGlossary.txt",
                Title = "Export Finance Glossary"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            var favorites = _glossaryService.Terms.Where(t => t.IsFavorite).ToList();
            if (favorites.Count == 0)
            {
                MessageBox.Show("You have no favorites yet. Mark a few terms as favorites first.",
                    "No Favorites", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var sb = new StringBuilder();
            sb.AppendLine("My Finance Glossary");
            sb.AppendLine("====================");
            sb.AppendLine("Generated on: " + DateTime.Now);
            sb.AppendLine();

            foreach (var term in favorites.OrderBy(t => t.Term))
            {
                sb.AppendLine(term.Term + " (" + term.Category + ")");
                sb.AppendLine("Definition: " + term.Definition);
                sb.AppendLine("Example: " + term.Example);
                if (!string.IsNullOrWhiteSpace(term.Notes))
                {
                    sb.AppendLine("My Notes: " + term.Notes);
                }
                sb.AppendLine(new string('-', 40));
            }

            System.IO.File.WriteAllText(dialog.FileName, sb.ToString());
            MessageBox.Show("Glossary exported successfully.",
                "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
