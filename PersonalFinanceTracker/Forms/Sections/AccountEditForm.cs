using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using PersonalFinanceTracker.Data;
using PersonalFinanceTracker.Models;

namespace PersonalFinanceTracker.Forms.Sections
{
    public class AccountEditForm : Form
    {
        private readonly AccountRepository _repo = new AccountRepository();
        private readonly Account _editing;

        private TextBox _nameBox;
        private ComboBox _typeBox;
        private TextBox _balanceBox;

        public Account Result { get; private set; }

        public AccountEditForm(Account account)
        {
            _editing = account;
            Build();
            if (_editing != null) Populate();
        }

        private void Build()
        {
            Text = _editing == null ? "Add Account" : "Edit Account";
            Width = 380;
            Height = 290;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9.5f);

            Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8, BackColor = Color.FromArgb(79, 70, 229) });

            AddLabel("Name", 36);
            _nameBox = new TextBox { Left = 140, Top = 34, Width = 200 };

            AddLabel("Type", 74);
            _typeBox = new ComboBox { Left = 140, Top = 72, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            _typeBox.Items.AddRange(new object[] { "Cash", "Bank", "Card", "Wallet" });
            _typeBox.SelectedIndex = 0;

            AddLabel("Opening Balance", 112);
            _balanceBox = new TextBox { Left = 140, Top = 110, Width = 200, Text = "0" };

            var saveBtn = new Button
            {
                Text = "Save", Left = 150, Top = 190, Width = 90, Height = 32,
                BackColor = Color.FromArgb(79, 70, 229), ForeColor = Color.White, FlatStyle = FlatStyle.Flat
            };
            saveBtn.FlatAppearance.BorderSize = 0;
            saveBtn.Click += Save_Click;
            var cancelBtn = new Button { Text = "Cancel", Left = 250, Top = 190, Width = 90, Height = 32, DialogResult = DialogResult.Cancel };

            Controls.Add(_nameBox);
            Controls.Add(_typeBox);
            Controls.Add(_balanceBox);
            Controls.Add(saveBtn);
            Controls.Add(cancelBtn);
            CancelButton = cancelBtn;
        }

        private void AddLabel(string text, int top)
        {
            Controls.Add(new Label { Text = text, Left = 24, Top = top + 2, Width = 110, ForeColor = Color.FromArgb(55, 65, 81) });
        }

        private void Populate()
        {
            _nameBox.Text = _editing.Name;
            _typeBox.SelectedItem = _editing.Type;
            _balanceBox.Text = _editing.OpeningBalance.ToString(CultureInfo.InvariantCulture);
        }

        private void Save_Click(object sender, EventArgs e)
        {
            string name = (_nameBox.Text ?? "").Trim();
            if (name.Length < 2)
            {
                Warn("Please enter an account name."); _nameBox.Focus(); return;
            }
            if (!decimal.TryParse(_balanceBox.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal balance))
            {
                Warn("Opening balance must be a valid number."); _balanceBox.Focus(); return;
            }
            int excludeId = _editing?.Id ?? 0;
            if (_repo.NameExists(name, excludeId))
            {
                Warn("Another account already uses the name " + name + "."); _nameBox.Focus(); return;
            }

            Result = new Account
            {
                Id = _editing?.Id ?? 0,
                Name = name,
                Type = _typeBox.SelectedItem.ToString(),
                OpeningBalance = balance
            };
            DialogResult = DialogResult.OK;
            Close();
        }

        private void Warn(string message)
        {
            MessageBox.Show(message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
