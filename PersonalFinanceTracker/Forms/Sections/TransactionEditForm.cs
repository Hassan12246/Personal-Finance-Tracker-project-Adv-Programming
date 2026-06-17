using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using PersonalFinanceTracker.Data;
using PersonalFinanceTracker.Models;

namespace PersonalFinanceTracker.Forms.Sections
{
    public class TransactionEditForm : Form
    {
        private readonly AccountRepository _accountsRepo = new AccountRepository();
        private readonly CategoryRepository _categoriesRepo = new CategoryRepository();
        private readonly Transaction _editing;

        private DateTimePicker _datePicker;
        private ComboBox _categoryBox;
        private ComboBox _accountBox;
        private TextBox _amountBox;
        private TextBox _noteBox;
        private Label _typeLabel;

        public Transaction Result { get; private set; }

        public TransactionEditForm(Transaction txn)
        {
            _editing = txn;
            Build();
            LoadLookups();
            if (_editing != null) Populate();
            UpdateTypeLabel();
        }

        private void Build()
        {
            Text = _editing == null ? "Add Transaction" : "Edit Transaction";
            Width = 420;
            Height = 360;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9.5f);

            var banner = new Panel { Dock = DockStyle.Top, Height = 8, BackColor = Color.FromArgb(79, 70, 229) };
            Controls.Add(banner);

            AddLabel("Date", 30);
            _datePicker = new DateTimePicker { Left = 150, Top = 28, Width = 230, Format = DateTimePickerFormat.Short, Value = DateTime.Today };

            AddLabel("Category", 68);
            _categoryBox = new ComboBox { Left = 150, Top = 66, Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };
            _categoryBox.SelectedIndexChanged += (s, e) => UpdateTypeLabel();

            AddLabel("Account", 106);
            _accountBox = new ComboBox { Left = 150, Top = 104, Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };

            AddLabel("Amount", 144);
            _amountBox = new TextBox { Left = 150, Top = 142, Width = 230 };

            AddLabel("Note", 182);
            _noteBox = new TextBox { Left = 150, Top = 180, Width = 230 };

            AddLabel("Type", 220);
            _typeLabel = new Label
            {
                Left = 150, Top = 220, Width = 230, Height = 22,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(79, 70, 229),
                Text = "-"
            };

            var saveBtn = new Button
            {
                Text = "Save", Left = 190, Top = 270, Width = 90, Height = 32,
                BackColor = Color.FromArgb(79, 70, 229), ForeColor = Color.White, FlatStyle = FlatStyle.Flat
            };
            saveBtn.FlatAppearance.BorderSize = 0;
            saveBtn.Click += Save_Click;
            var cancelBtn = new Button { Text = "Cancel", Left = 290, Top = 270, Width = 90, Height = 32, DialogResult = DialogResult.Cancel };

            Controls.Add(_datePicker);
            Controls.Add(_categoryBox);
            Controls.Add(_accountBox);
            Controls.Add(_amountBox);
            Controls.Add(_noteBox);
            Controls.Add(_typeLabel);
            Controls.Add(saveBtn);
            Controls.Add(cancelBtn);
            CancelButton = cancelBtn;
        }

        private void AddLabel(string text, int top)
        {
            Controls.Add(new Label { Text = text, Left = 24, Top = top + 2, Width = 120, ForeColor = Color.FromArgb(55, 65, 81) });
        }

        private void LoadLookups()
        {
            _categoryBox.DataSource = _categoriesRepo.GetAll();
            _accountBox.DataSource = _accountsRepo.GetAll();
        }

        private void Populate()
        {
            SelectComboItem(_categoryBox, c => ((Category)c).Id == _editing.CategoryId);
            SelectComboItem(_accountBox, a => ((Account)a).Id == _editing.AccountId);
            _datePicker.Value = _editing.TxnDate;
            _amountBox.Text = _editing.Amount.ToString(CultureInfo.InvariantCulture);
            _noteBox.Text = _editing.Note;
        }

        private void SelectComboItem(ComboBox box, Func<object, bool> match)
        {
            for (int i = 0; i < box.Items.Count; i++)
                if (match(box.Items[i])) { box.SelectedIndex = i; return; }
        }

        private Category SelectedCategory() { return _categoryBox.SelectedItem as Category; }
        private Account SelectedAccount() { return _accountBox.SelectedItem as Account; }

        private void UpdateTypeLabel()
        {
            var category = SelectedCategory();
            if (category == null) { _typeLabel.Text = "-"; return; }
            _typeLabel.Text = category.Type;
            _typeLabel.ForeColor = category.Type == "Income"
                ? Color.FromArgb(5, 150, 105)
                : Color.FromArgb(220, 38, 38);
        }

        private void Save_Click(object sender, EventArgs e)
        {
            var category = SelectedCategory();
            var account = SelectedAccount();

            if (category == null) { Warn("Please choose a category."); return; }
            if (account == null) { Warn("Please choose an account."); return; }
            if (!decimal.TryParse(_amountBox.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount) || amount <= 0)
            {
                Warn("Amount must be a number greater than 0."); _amountBox.Focus(); return;
            }

            Result = new Transaction
            {
                Id = _editing?.Id ?? 0,
                TxnDate = _datePicker.Value.Date,
                AccountId = account.Id,
                CategoryId = category.Id,
                Amount = amount,
                Type = category.Type,
                Note = (_noteBox.Text ?? "").Trim()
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
