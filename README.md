# Personal Finance Tracker

A desktop **Personal Finance Tracker** built with **C# / Windows Forms (.NET 8)** and
**ADO.NET** over a **SQLite** database. It records income and expense transactions
across multiple accounts and categories, and visualizes them on a dashboard.

> Course project for **Advanced Programming (COSC-5136)**.

---

## Features

- **Transactions** – add / edit / delete income and expense entries (date, account,
  category, amount, note); the entry's type follows the chosen category
- **Categories** – manage income and expense categories
- **Accounts** – manage accounts (Cash, Bank, Card, Wallet) with opening balances
- **Dashboard** – summary cards (income, expenses, net balance, transaction count)
  plus three charts: expenses by category (pie), expenses by month (bar), and a
  net-balance trend (line)
- **Search & filter**, **column sorting** (click a header), a **status bar**
  (signed-in user, totals, last action), an **async** transactions load with a
  **loading indicator**

## Project structure

```
PersonalFinanceTracker/
├── PersonalFinanceTracker.sln
└── PersonalFinanceTracker/
    ├── Program.cs
    ├── AppSession.cs
    ├── App.config                 ← connection string
    ├── Models/                    ← Account, Category, Transaction (+ TransactionView)
    ├── Data/                      ← ADO.NET data access layer
    │   ├── DatabaseHelper.cs      ← connection + schema + seed data
    │   ├── AccountRepository.cs
    │   ├── CategoryRepository.cs
    │   ├── TransactionRepository.cs   ← includes an async method
    │   └── StatsRepository.cs     ← aggregate queries for the charts
    ├── Controls/
    │   └── SimpleChart.cs         ← reusable GDI+ bar / pie / line chart
    └── Forms/
        ├── ISection.cs
        ├── MainForm.cs            ← header band + tabbed navigation + status bar
        └── Sections/
            ├── DashboardControl.cs
            ├── TransactionsControl.cs + TransactionEditForm.cs
            ├── CategoriesControl.cs   + CategoryEditForm.cs
            └── AccountsControl.cs     + AccountEditForm.cs
```

The app is layered: **UI (Forms)** → **Data Access Layer (Data)** → **Database**.
Forms call repository methods and never write SQL directly. The connection string
lives only in `App.config`, read once by `DatabaseHelper`.

## How to run

1. Install **Visual Studio 2022 Community** (free) with the **".NET desktop
   development"** workload.
2. Open `PersonalFinanceTracker.sln`.
3. Press **F5**.

On first run the app creates `finance.db` automatically and seeds sample accounts,
categories and transactions, so there is nothing to set up. Delete `finance.db` for a
fresh start. The two NuGet packages restore automatically on the first build.

## Database schema

- **Accounts**(Id, Name, Type, OpeningBalance)
- **Categories**(Id, Name, Type)
- **Transactions**(Id, TxnDate, AccountId→Accounts, CategoryId→Categories, Amount, Type, Note, CreatedAt)

## How it maps to the acceptance criteria

| # | Criterion | Where it lives |
|---|-----------|----------------|
| 1 | Project Setup & Architecture | Layered folders: Models / Data / Controls / Forms |
| 2 | Database & Connection | `App.config` + `Data/DatabaseHelper.cs` (auto-create + seed) |
| 3 | Data Access Layer (ADO.NET) | `Data/*Repository.cs` — parameterized commands, `using` blocks |
| 4 | UI (Navigation & CRUD) | `MainForm` tabs + four section controls + edit dialogs |
| 5 | Validation & UX | Edit dialogs validate amounts, names, required fields |
| 6 | Charting Module | `Controls/SimpleChart.cs` + `DashboardControl` (pie / bar / line) |
| 7 | Code Quality & Organization | Consistent naming, one responsibility per file |
| 8 | Demo & Individual Viva | See the notes below |

### Bonus features implemented
- Search + type filter (Transactions, Categories, Accounts)
- Dashboard combining stats + charts on one page
- Async operation: `TransactionRepository.GetAllViewAsync` used by the transactions list
- Status bar (user / totals / last action)
- Column sorting by clicking a grid header
- Loading indicator while the transactions list loads

## Notes for the viva

Be ready to explain, in your own words:
- Why SQL parameters (`$id`) are used instead of concatenating SQL (SQL injection).
- The flow when you save a transaction: validation → repository `Insert/Update` → list reload.
- How `SimpleChart.OnPaint` turns a dictionary of values into bars, pie slices, or a line.
- The difference between `GetAllView` and `GetAllViewAsync` and why async keeps the window responsive.
- How the dashboard's net-balance trend is built by accumulating monthly net totals.
