using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using PersonalFinanceTracker.Controls;
using PersonalFinanceTracker.Data;

namespace PersonalFinanceTracker.Forms.Sections
{
    public class DashboardControl : UserControl, ISection
    {
        private readonly MainForm _main;
        private readonly StatsRepository _stats = new StatsRepository();

        public DashboardControl(MainForm main)
        {
            _main = main;
            Dock = DockStyle.Fill;
            BackColor = Color.FromArgb(243, 244, 246);
            Build();
        }

        public void ReloadData()
        {
            Controls.Clear();
            Build();
        }

        private void Build()
        {
            decimal income = _stats.TotalByType("Income");
            decimal expense = _stats.TotalByType("Expense");
            decimal net = income - expense;
            int txns = _stats.CountTransactions();

            var cards = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 96,
                ColumnCount = 4,
                RowCount = 1
            };
            for (int i = 0; i < 4; i++)
                cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

            cards.Controls.Add(MakeCard("INCOME", income.ToString("#,0"), Color.FromArgb(16, 185, 129)), 0, 0);
            cards.Controls.Add(MakeCard("EXPENSES", expense.ToString("#,0"), Color.FromArgb(225, 29, 72)), 1, 0);
            cards.Controls.Add(MakeCard("NET BALANCE", net.ToString("#,0"), Color.FromArgb(79, 70, 229)), 2, 0);
            cards.Controls.Add(MakeCard("TRANSACTIONS", txns.ToString(), Color.FromArgb(244, 114, 22)), 3, 0);

            var charts = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(0, 10, 0, 0)
            };
            charts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            charts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            charts.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            charts.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            var pie = new SimpleChart { Dock = DockStyle.Fill, Margin = new Padding(5), AccentColor = Color.FromArgb(225, 29, 72) };
            pie.SetData("Expenses by Category", ChartType.Pie, _stats.ExpensesByCategory());

            var bar = new SimpleChart { Dock = DockStyle.Fill, Margin = new Padding(5), AccentColor = Color.FromArgb(244, 114, 22) };
            bar.SetData("Expenses by Month", ChartType.Bar, _stats.ExpensesByMonth());

            var line = new SimpleChart { Dock = DockStyle.Fill, Margin = new Padding(5), AccentColor = Color.FromArgb(79, 70, 229) };
            line.SetData("Net Balance Trend", ChartType.Line, Cumulative(_stats.NetByMonth()));

            var summary = MakeIncomeExpensePanel(income, expense);

            charts.Controls.Add(pie, 0, 0);
            charts.Controls.Add(bar, 1, 0);
            charts.Controls.Add(line, 0, 1);
            charts.Controls.Add(summary, 1, 1);

            Controls.Add(charts);
            Controls.Add(cards);

            _main.SetStatus("Dashboard", txns + " transactions");
        }

        private static Dictionary<string, double> Cumulative(Dictionary<string, double> monthly)
        {
            var result = new Dictionary<string, double>();
            double running = 0;
            foreach (var pair in monthly)
            {
                running += pair.Value;
                result[pair.Key] = running;
            }
            return result;
        }

        private Control MakeCard(string caption, string value, Color accent)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(5),
                BackColor = Color.White,
                Padding = new Padding(16, 12, 12, 12)
            };
            var accentBar = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = accent };
            var captionLabel = new Label
            {
                Text = caption,
                Dock = DockStyle.Top,
                Height = 18,
                ForeColor = Color.FromArgb(120, 120, 130),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold)
            };
            var valueLabel = new Label
            {
                Text = value,
                Dock = DockStyle.Fill,
                ForeColor = accent,
                Font = new Font("Segoe UI", 21f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            panel.Controls.Add(valueLabel);
            panel.Controls.Add(captionLabel);
            panel.Controls.Add(accentBar);
            return panel;
        }

        private Control MakeIncomeExpensePanel(decimal income, decimal expense)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(5),
                BackColor = Color.White,
                Padding = new Padding(18)
            };
            var heading = new Label
            {
                Text = "Income vs Expenses",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 41, 55)
            };

            decimal total = income + expense;
            int incomePct = total > 0 ? (int)Math.Round((double)(income / total) * 100) : 0;

            var incomeLabel = new Label
            {
                Text = "Income      " + income.ToString("#,0") + "  (" + incomePct + "%)",
                Dock = DockStyle.Top,
                Height = 26,
                ForeColor = Color.FromArgb(16, 185, 129),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };
            var expenseLabel = new Label
            {
                Text = "Expenses   " + expense.ToString("#,0") + "  (" + (100 - incomePct) + "%)",
                Dock = DockStyle.Top,
                Height = 26,
                ForeColor = Color.FromArgb(225, 29, 72),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };
            var savings = new Label
            {
                Text = "Saved this period: " + (income - expense).ToString("#,0"),
                Dock = DockStyle.Top,
                Height = 26,
                ForeColor = Color.FromArgb(79, 70, 229),
                Font = new Font("Segoe UI", 10f)
            };

            panel.Controls.Add(savings);
            panel.Controls.Add(expenseLabel);
            panel.Controls.Add(incomeLabel);
            panel.Controls.Add(heading);
            return panel;
        }
    }
}
