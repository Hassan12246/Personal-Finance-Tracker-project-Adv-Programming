using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PersonalFinanceTracker.Data;
using PersonalFinanceTracker.Models;

namespace PersonalFinanceTracker.Forms.Sections
{
    public class AccountsControl : UserControl, ISection
    {
        private readonly MainForm _main;
        private readonly AccountRepository _repo = new AccountRepository();

        private DataGridView _grid;
        private TextBox _searchBox;
        private List<Account> _all = new List<Account>();
        private string _sortColumn = "Name";
        private bool _sortAscending = true;

        public AccountsControl(MainForm main)
        {
            _main = main;
            Dock = DockStyle.Fill;
            BackColor = Color.FromArgb(243, 244, 246);
            Build();
            LoadData();
        }

        public void ReloadData()
        {
            LoadData();
        }

        private void Build()
        {
            var toolbar = new Panel { Dock = DockStyle.Top, Height = 46 };
            var addBtn = MakeButton("Add", 0, Color.FromArgb(79, 70, 229)); addBtn.Click += (s, e) => AddItem();
            var editBtn = MakeButton("Edit", 78, Color.FromArgb(99, 102, 241)); editBtn.Click += (s, e) => EditItem();
            var delBtn = MakeButton("Delete", 156, Color.FromArgb(225, 29, 72)); delBtn.Click += (s, e) => DeleteItem();
            var refreshBtn = MakeButton("Refresh", 234, Color.FromArgb(107, 114, 128)); refreshBtn.Click += (s, e) => LoadData();

            _searchBox = new TextBox { Left = 324, Top = 11, Width = 200, PlaceholderText = "Search account..." };
            _searchBox.TextChanged += (s, e) => ApplyFilter();

            toolbar.Controls.Add(addBtn);
            toolbar.Controls.Add(editBtn);
            toolbar.Controls.Add(delBtn);
            toolbar.Controls.Add(refreshBtn);
            toolbar.Controls.Add(_searchBox);

            _grid = MakeGrid();
            _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditItem(); };
            _grid.ColumnHeaderMouseClick += Grid_ColumnHeaderMouseClick;

            Controls.Add(_grid);
            Controls.Add(toolbar);
        }

        private DataGridView MakeGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill, BackgroundColor = Color.White, AutoGenerateColumns = false,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
                RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BorderStyle = BorderStyle.None, EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(229, 231, 235), ColumnHeadersHeight = 38
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(49, 46, 129);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(49, 46, 129);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 231, 255);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(31, 41, 55);
            grid.RowTemplate.Height = 30;

            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", DataPropertyName = "Id", HeaderText = "ID", FillWeight = 20 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name", DataPropertyName = "Name", HeaderText = "Account", FillWeight = 60 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Type", DataPropertyName = "Type", HeaderText = "Type", FillWeight = 40 });
            var bal = new DataGridViewTextBoxColumn { Name = "OpeningBalance", DataPropertyName = "OpeningBalance", HeaderText = "Opening Balance", FillWeight = 55 };
            bal.DefaultCellStyle.Format = "#,0.##";
            bal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            grid.Columns.Add(bal);
            return grid;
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

        private void LoadData()
        {
            _all = _repo.GetAll();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string search = (_searchBox.Text ?? "").Trim().ToLowerInvariant();
            IEnumerable<Account> query = _all;
            if (search.Length > 0)
                query = query.Where(a =>
                    (a.Name ?? "").ToLowerInvariant().Contains(search) ||
                    (a.Type ?? "").ToLowerInvariant().Contains(search));
            var list = Sort(query.ToList());
            _grid.DataSource = list;
            _main.SetStatus("Showing " + list.Count + " of " + _all.Count + " accounts", string.Empty);
        }

        private List<Account> Sort(List<Account> list)
        {
            switch (_sortColumn)
            {
                case "Id": return _sortAscending ? list.OrderBy(a => a.Id).ToList() : list.OrderByDescending(a => a.Id).ToList();
                case "Type": return _sortAscending ? list.OrderBy(a => a.Type).ToList() : list.OrderByDescending(a => a.Type).ToList();
                case "OpeningBalance": return _sortAscending ? list.OrderBy(a => a.OpeningBalance).ToList() : list.OrderByDescending(a => a.OpeningBalance).ToList();
                default: return _sortAscending ? list.OrderBy(a => a.Name).ToList() : list.OrderByDescending(a => a.Name).ToList();
            }
        }

        private void Grid_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string column = _grid.Columns[e.ColumnIndex].Name;
            if (_sortColumn == column) _sortAscending = !_sortAscending;
            else { _sortColumn = column; _sortAscending = true; }
            ApplyFilter();
        }

        private Account Selected()
        {
            return _grid.CurrentRow?.DataBoundItem as Account;
        }

        private void AddItem()
        {
            using (var dialog = new AccountEditForm(null))
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _repo.Insert(dialog.Result); LoadData();
                }
        }

        private void EditItem()
        {
            var account = Selected();
            if (account == null) { Info("Please select an account to edit."); return; }
            using (var dialog = new AccountEditForm(account))
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _repo.Update(dialog.Result); LoadData();
                }
        }

        private void DeleteItem()
        {
            var account = Selected();
            if (account == null) { Info("Please select an account to delete."); return; }
            if (MessageBox.Show("Delete account " + account.Name + "?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                _repo.Delete(account.Id); LoadData();
            }
            catch (Exception ex)
            {
                Info("Could not delete this account. It may be used by a transaction.\n\n" + ex.Message);
            }
        }

        private void Info(string message)
        {
            MessageBox.Show(message, "Accounts", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
