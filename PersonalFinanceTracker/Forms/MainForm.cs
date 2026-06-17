using System;
using System.Drawing;
using System.Windows.Forms;
using PersonalFinanceTracker.Forms.Sections;

namespace PersonalFinanceTracker.Forms
{
    public class MainForm : Form
    {
        private TabControl _tabs;
        private StatusStrip _statusStrip;
        private ToolStripStatusLabel _userLabel;
        private ToolStripStatusLabel _infoLabel;
        private ToolStripStatusLabel _actionLabel;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Personal Finance Tracker";
            Width = 1060;
            Height = 700;
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(940, 620);
            BackColor = Color.FromArgb(243, 244, 246);
            Font = new Font("Segoe UI", 9f);

            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Color.FromArgb(49, 46, 129)
            };
            var appTitle = new Label
            {
                Text = "Personal Finance Tracker",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 15f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 16)
            };
            var subtitle = new Label
            {
                Text = "Track income, expenses and balances",
                ForeColor = Color.FromArgb(199, 197, 240),
                Font = new Font("Segoe UI", 9f),
                AutoSize = true,
                Location = new Point(23, 42)
            };
            header.Controls.Add(subtitle);
            header.Controls.Add(appTitle);

            _statusStrip = new StatusStrip { BackColor = Color.FromArgb(224, 231, 255) };
            _userLabel = new ToolStripStatusLabel("Signed in: " + AppSession.CurrentUser);
            _infoLabel = new ToolStripStatusLabel(string.Empty) { Spring = true, TextAlign = ContentAlignment.MiddleRight };
            _actionLabel = new ToolStripStatusLabel("Ready")
            {
                BorderSides = ToolStripStatusLabelBorderSides.Left,
                BorderStyle = Border3DStyle.Etched
            };
            _statusStrip.Items.Add(_userLabel);
            _statusStrip.Items.Add(_infoLabel);
            _statusStrip.Items.Add(_actionLabel);

            _tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10f),
                Padding = new Point(18, 6),
                SizeMode = TabSizeMode.Fixed,
                ItemSize = new Size(150, 30)
            };

            AddTab("Dashboard", new DashboardControl(this));
            AddTab("Transactions", new TransactionsControl(this));
            AddTab("Categories", new CategoriesControl(this));
            AddTab("Accounts", new AccountsControl(this));

            _tabs.SelectedIndexChanged += Tabs_SelectedIndexChanged;

            Controls.Add(_tabs);
            Controls.Add(header);
            Controls.Add(_statusStrip);
        }

        private void AddTab(string title, UserControl control)
        {
            var page = new TabPage(title) { BackColor = Color.FromArgb(243, 244, 246), Padding = new Padding(12) };
            control.Dock = DockStyle.Fill;
            page.Controls.Add(control);
            _tabs.TabPages.Add(page);
        }

        private void Tabs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_tabs.SelectedTab == null || _tabs.SelectedTab.Controls.Count == 0) return;
            var section = _tabs.SelectedTab.Controls[0] as ISection;
            if (section != null) section.ReloadData();
        }

        public void SetStatus(string action, string info)
        {
            _actionLabel.Text = action;
            _infoLabel.Text = info;
        }
    }
}
