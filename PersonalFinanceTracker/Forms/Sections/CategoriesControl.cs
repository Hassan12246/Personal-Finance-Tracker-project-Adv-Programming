using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PersonalFinanceTracker.Data;
using PersonalFinanceTracker.Models;

namespace PersonalFinanceTracker.Forms.Sections
{
    public class CategoriesControl : UserControl, ISection
    {
        private readonly MainForm _main;
        private readonly CategoryRepository _repo = new CategoryRepository();

        private DataGridView _grid;
        private TextBox _searchBox;
        private ComboBox _typeFilter;
        private List<Category> _all = new List<Category>();
        private string _sortColumn = "Name";
        private bool _sortAscending = true;

        public CategoriesControl(MainForm main)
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

            _searchBox = new TextBox { Left = 324, Top = 11, Width = 180, PlaceholderText = "Search category..." };
            _searchBox.TextChanged += (s, e) => ApplyFilter();

            _typeFilter = new ComboBox { Left = 514, Top = 11, Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
            _typeFilter.Items.AddRange(new object[] { "All types", "Income", "Expense" });
            _typeFilter.SelectedIndex = 0;
            _typeFilter.SelectedIndexChanged += (s, e) => ApplyFilter();

            toolbar.Controls.Add(addBtn);
            toolbar.Controls.Add(editBtn);
            toolbar.Controls.Add(delBtn);
            toolbar.Controls.Add(refreshBtn);
            toolbar.Controls.Add(_searchBox);
            toolbar.Controls.Add(_typeFilter);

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

            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", DataPropertyName = "Id", HeaderText = "ID", FillWeight = 25 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name", DataPropertyName = "Name", HeaderText = "Category", FillWeight = 80 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Type", DataPropertyName = "Type", HeaderText = "Type", FillWeight = 50 });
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
            string type = _typeFilter.SelectedIndex <= 0 ? null : _typeFilter.SelectedItem.ToString();

            IEnumerable<Category> query = _all;
            if (search.Length > 0)
                query = query.Where(c => (c.Name ?? "").ToLowerInvariant().Contains(search));
            if (type != null)
                query = query.Where(c => c.Type == type);

            var list = Sort(query.ToList());
            _grid.DataSource = list;
            _main.SetStatus("Showing " + list.Count + " of " + _all.Count + " categories", string.Empty);
        }

        private List<Category> Sort(List<Category> list)
        {
            switch (_sortColumn)
            {
                case "Id": return _sortAscending ? list.OrderBy(c => c.Id).ToList() : list.OrderByDescending(c => c.Id).ToList();
                case "Type": return _sortAscending ? list.OrderBy(c => c.Type).ToList() : list.OrderByDescending(c => c.Type).ToList();
                default: return _sortAscending ? list.OrderBy(c => c.Name).ToList() : list.OrderByDescending(c => c.Name).ToList();
            }
        }

        private void Grid_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string column = _grid.Columns[e.ColumnIndex].Name;
            if (_sortColumn == column) _sortAscending = !_sortAscending;
            else { _sortColumn = column; _sortAscending = true; }
            ApplyFilter();
        }

        private Category Selected()
        {
            return _grid.CurrentRow?.DataBoundItem as Category;
        }

        private void AddItem()
        {
            using (var dialog = new CategoryEditForm(null))
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _repo.Insert(dialog.Result); LoadData();
                }
        }

        private void EditItem()
        {
            var category = Selected();
            if (category == null) { Info("Please select a category to edit."); return; }
            using (var dialog = new CategoryEditForm(category))
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _repo.Update(dialog.Result); LoadData();
                }
        }

        private void DeleteItem()
        {
            var category = Selected();
            if (category == null) { Info("Please select a category to delete."); return; }
            if (MessageBox.Show("Delete category " + category.Name + "?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                _repo.Delete(category.Id); LoadData();
            }
            catch (Exception ex)
            {
                Info("Could not delete this category. It may be used by a transaction.\n\n" + ex.Message);
            }
        }

        private void Info(string message)
        {
            MessageBox.Show(message, "Categories", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
