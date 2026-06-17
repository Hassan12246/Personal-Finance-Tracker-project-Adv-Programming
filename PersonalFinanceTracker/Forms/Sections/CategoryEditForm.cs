using System;
using System.Drawing;
using System.Windows.Forms;
using PersonalFinanceTracker.Models;

namespace PersonalFinanceTracker.Forms.Sections
{
    public class CategoryEditForm : Form
    {
        private readonly Category _editing;
        private TextBox _nameBox;
        private ComboBox _typeBox;

        public Category Result { get; private set; }

        public CategoryEditForm(Category category)
        {
            _editing = category;
            Build();
            if (_editing != null) Populate();
        }

        private void Build()
        {
            Text = _editing == null ? "Add Category" : "Edit Category";
            Width = 380;
            Height = 250;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9.5f);

            Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8, BackColor = Color.FromArgb(79, 70, 229) });

            AddLabel("Name", 36);
            _nameBox = new TextBox { Left = 130, Top = 34, Width = 210 };

            AddLabel("Type", 74);
            _typeBox = new ComboBox { Left = 130, Top = 72, Width = 210, DropDownStyle = ComboBoxStyle.DropDownList };
            _typeBox.Items.AddRange(new object[] { "Income", "Expense" });
            _typeBox.SelectedIndex = 1;

            var saveBtn = new Button
            {
                Text = "Save", Left = 150, Top = 150, Width = 90, Height = 32,
                BackColor = Color.FromArgb(79, 70, 229), ForeColor = Color.White, FlatStyle = FlatStyle.Flat
            };
            saveBtn.FlatAppearance.BorderSize = 0;
            saveBtn.Click += Save_Click;
            var cancelBtn = new Button { Text = "Cancel", Left = 250, Top = 150, Width = 90, Height = 32, DialogResult = DialogResult.Cancel };

            Controls.Add(_nameBox);
            Controls.Add(_typeBox);
            Controls.Add(saveBtn);
            Controls.Add(cancelBtn);
            CancelButton = cancelBtn;
        }

        private void AddLabel(string text, int top)
        {
            Controls.Add(new Label { Text = text, Left = 24, Top = top + 2, Width = 100, ForeColor = Color.FromArgb(55, 65, 81) });
        }

        private void Populate()
        {
            _nameBox.Text = _editing.Name;
            _typeBox.SelectedItem = _editing.Type;
        }

        private void Save_Click(object sender, EventArgs e)
        {
            string name = (_nameBox.Text ?? "").Trim();
            if (name.Length < 2)
            {
                MessageBox.Show("Please enter a category name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _nameBox.Focus();
                return;
            }

            Result = new Category
            {
                Id = _editing?.Id ?? 0,
                Name = name,
                Type = _typeBox.SelectedItem.ToString()
            };
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
