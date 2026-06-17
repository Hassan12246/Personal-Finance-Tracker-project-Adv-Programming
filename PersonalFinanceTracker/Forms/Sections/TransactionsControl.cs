using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using PersonalFinanceTracker.Data;
using PersonalFinanceTracker.Models;

namespace PersonalFinanceTracker.Forms.Sections
{
    public class TransactionsControl : UserControl, ISection
    {
        private readonly MainForm _main;
        private readonly TransactionRepository _repo = new TransactionRepository();

        private DataGridView _grid;
        private TextBox _searchBox;
        private ComboBox _typeFilter;
        private Label _loadingLabel;
        private Panel _toolbar;

        private List<TransactionView> _all = new List<TransactionView>();
        private string _sortColumn = "TxnDate";
        private bool _sortAscending = false;

        public TransactionsControl(MainForm main)
        {
            _main = main;
            Dock = DockStyle.Fill;
            BackColor = Color.FromArgb(243, 244, 246);
            Build();
            _ = LoadAsync();
        }

        public void ReloadData()
        {
            _ = LoadAsync();
        }

        private void Build()
        {
            _toolbar = new Panel { Dock = DockStyle.Top, Height = 46 };

            var addBtn = MakeButton("Add", 0, Color.FromArgb(79, 70, 229)); addBtn.Click += (s, e) => AddItem();
            var editBtn = MakeButton("Edit", 78, Color.FromArgb(99, 102, 241)); editBtn.Click += (s, e) => EditItem();
            var delBtn = MakeButton("Delete", 156, Color.FromArgb(225, 29, 72)); delBtn.Click += (s, e) => DeleteItem();
            var refreshBtn = MakeButton("Refresh", 234, Color.FromArgb(107, 114, 128)); refreshBtn.Click += async (s, e) => await LoadAsync();

            _searchBox = new TextBox { Left = 324, Top = 11, Width = 200, PlaceholderText = "Search note / category / account..." };
            _searchBox.TextChanged += (s, e) => ApplyFilter();

            _typeFilter = new ComboBox { Left = 534, Top = 11, Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
            _typeFilter.Items.AddRange(new object[] { "All types", "Income", "Expense" });
            _typeFilter.SelectedIndex = 0;
            _typeFilter.SelectedIndexChanged += (s, e) => ApplyFilter();

            _toolbar.Controls.Add(addBtn);
            _toolbar.Controls.Add(editBtn);
            _toolbar.Controls.Add(delBtn);
            _toolbar.Controls.Add(refreshBtn);
            _toolbar.Controls.Add(_searchBox);
            _toolbar.Controls.Add(_typeFilter);

            _grid = MakeGrid();
            _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditItem(); };
            _grid.ColumnHeaderMouseClick += Grid_ColumnHeaderMouseClick;
            _grid.CellFormatting += Grid_CellFormatting;

            _loadingLabel = new Label
            {
                Text = "Loading transactions...",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 11f, FontStyle.Italic),
                ForeColor = Color.Gray,
                BackColor = Color.White,
                Visible = false
            };

            Controls.Add(_grid);
            Controls.Add(_loadingLabel);
            Controls.Add(_toolbar);
        }

        private DataGridView MakeGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(229, 231, 235),
                ColumnHeadersHeight = 38
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(49, 46, 129);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(49, 46, 129);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 231, 255);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(31, 41, 55);
            grid.RowTemplate.Height = 30;

            var date = new DataGridViewTextBoxColumn { Name = "TxnDate", DataPropertyName = "TxnDate", HeaderText = "Date", FillWeight = 45 };
            date.DefaultCellStyle.Format = "yyyy-MM-dd";
            grid.Columns.Add(date);
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "CategoryName", DataPropertyName = "CategoryName", HeaderText = "Category", FillWeight = 60 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "AccountName", DataPropertyName = "AccountName", HeaderText = "Account", FillWeight = 55 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Type", DataPropertyName = "Type", HeaderText = "Type", FillWeight = 40 });
            var amount = new DataGridViewTextBoxColumn { Name = "Amount", DataPropertyName = "Amount", HeaderText = "Amount", FillWeight = 50 };
            amount.DefaultCellStyle.Format = "#,0.##";
            amount.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            grid.Columns.Add(amount);
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Note", DataPropertyName = "Note", HeaderText = "Note", FillWeight = 80 });
            return grid;
        }

        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (_grid.Columns[e.ColumnIndex].Name != "Type") return;
            string value = e.Value as string;
            if (value == "Income")
                e.CellStyle.ForeColor = Color.FromArgb(5, 150, 105);
            else if (value == "Expense")
                e.CellStyle.ForeColor = Color.FromArgb(220, 38, 38);
        }

        private Button MakeButton(string text, int left, Color color)
        {
            var b = new Button
            {
                Text = text, Left = left, Top = 8, Width = 72, Height = 30,
                FlatStyle = FlatStyle.Flat, BackColor = color, ForeColor = Color.White, Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9f)
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private async Task LoadAsync()
        {
            if (_loadingLabel == null) return;
            _loadingLabel.Visible = true;
            _grid.Visible = false;
            _toolbar.Enabled = false;
            try
            {
                _all = await _repo.GetAllViewAsync();
                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load transactions:\n\n" + ex.Message, "Transactions",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _loadingLabel.Visible = false;
                _grid.Visible = true;
                _toolbar.Enabled = true;
            }
        }

        private void ApplyFilter()
        {
            string search = (_searchBox.Text ?? "").Trim().ToLowerInvariant();
            string type = _typeFilter.SelectedIndex <= 0 ? null : _typeFilter.SelectedItem.ToString();

            IEnumerable<TransactionView> query = _all;
            if (search.Length > 0)
                query = query.Where(t =>
                    (t.Note ?? "").ToLowerInvariant().Contains(search) ||
                    (t.CategoryName ?? "").ToLowerInvariant().Contains(search) ||
                    (t.AccountName ?? "").ToLowerInvariant().Contains(search));
            if (type != null)
                query = query.Where(t => t.Type == type);

            var list = Sort(query.ToList());
            _grid.DataSource = list;

            decimal shownTotal = list.Sum(t => t.Type == "Income" ? t.Amount : -t.Amount);
            _main.SetStatus("Showing " + list.Count + " of " + _all.Count + " transactions", "Net shown: " + shownTotal.ToString("#,0"));
        }

        private List<TransactionView> Sort(List<TransactionView> list)
        {
            switch (_sortColumn)
            {
                case "CategoryName": return _sortAscending ? list.OrderBy(t => t.CategoryName).ToList() : list.OrderByDescending(t => t.CategoryName).ToList();
                case "AccountName": return _sortAscending ? list.OrderBy(t => t.AccountName).ToList() : list.OrderByDescending(t => t.AccountName).ToList();
                case "Type": return _sortAscending ? list.OrderBy(t => t.Type).ToList() : list.OrderByDescending(t => t.Type).ToList();
                case "Amount": return _sortAscending ? list.OrderBy(t => t.Amount).ToList() : list.OrderByDescending(t => t.Amount).ToList();
                case "Note": return _sortAscending ? list.OrderBy(t => t.Note).ToList() : list.OrderByDescending(t => t.Note).ToList();
                default: return _sortAscending ? list.OrderBy(t => t.TxnDate).ToList() : list.OrderByDescending(t => t.TxnDate).ToList();
            }
        }

        private void Grid_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string column = _grid.Columns[e.ColumnIndex].Name;
            if (_sortColumn == column) _sortAscending = !_sortAscending;
            else { _sortColumn = column; _sortAscending = true; }
            ApplyFilter();
        }

        private TransactionView Selected()
        {
            return _grid.CurrentRow?.DataBoundItem as TransactionView;
        }

        private void AddItem()
        {
            using (var dialog = new TransactionEditForm(null))
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _repo.Insert(dialog.Result);
                    _ = LoadAsync();
                }
        }

        private void EditItem()
        {
            var view = Selected();
            if (view == null) { Info("Please select a transaction to edit."); return; }
            var txn = _repo.GetById(view.Id);
            using (var dialog = new TransactionEditForm(txn))
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _repo.Update(dialog.Result);
                    _ = LoadAsync();
                }
        }

        private void DeleteItem()
        {
            var view = Selected();
            if (view == null) { Info("Please select a transaction to delete."); return; }
            if (MessageBox.Show("Delete this " + view.Type.ToLowerInvariant() + " of " + view.Amount.ToString("#,0") + "?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            _repo.Delete(view.Id);
            _ = LoadAsync();
        }

        private void Info(string message)
        {
            MessageBox.Show(message, "Transactions", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
