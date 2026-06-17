using System;
using System.Configuration;
using Microsoft.Data.Sqlite;

namespace PersonalFinanceTracker.Data
{
    public static class DatabaseHelper
    {
        private static readonly string ConnectionString = LoadConnectionString();

        private static string LoadConnectionString()
        {
            try
            {
                var setting = ConfigurationManager.ConnectionStrings["FinanceDb"];
                if (setting != null && !string.IsNullOrWhiteSpace(setting.ConnectionString))
                    return setting.ConnectionString;
            }
            catch
            {
            }
            return "Data Source=finance.db";
        }

        public static string ConnectionStringValue
        {
            get { return ConnectionString; }
        }

        public static SqliteConnection GetConnection()
        {
            var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            using (var pragma = connection.CreateCommand())
            {
                pragma.CommandText = "PRAGMA foreign_keys = ON;";
                pragma.ExecuteNonQuery();
            }
            return connection;
        }

        public static void Initialize()
        {
            using (var connection = GetConnection())
            {
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS Accounts (
    Id             INTEGER PRIMARY KEY AUTOINCREMENT,
    Name           TEXT    NOT NULL UNIQUE,
    Type           TEXT    NOT NULL,
    OpeningBalance REAL    NOT NULL
);

CREATE TABLE IF NOT EXISTS Categories (
    Id   INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT    NOT NULL,
    Type TEXT    NOT NULL
);

CREATE TABLE IF NOT EXISTS Transactions (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    TxnDate    TEXT    NOT NULL,
    AccountId  INTEGER NOT NULL,
    CategoryId INTEGER NOT NULL,
    Amount     REAL    NOT NULL,
    Type       TEXT    NOT NULL,
    Note       TEXT,
    CreatedAt  TEXT    NOT NULL,
    FOREIGN KEY (AccountId)  REFERENCES Accounts(Id),
    FOREIGN KEY (CategoryId) REFERENCES Categories(Id)
);";
                    cmd.ExecuteNonQuery();
                }

                SeedIfEmpty(connection);
            }
        }

        private static void SeedIfEmpty(SqliteConnection connection)
        {
            long count;
            using (var countCmd = connection.CreateCommand())
            {
                countCmd.CommandText = "SELECT COUNT(*) FROM Accounts;";
                count = (long)countCmd.ExecuteScalar();
            }
            if (count > 0) return;

            using (var transaction = connection.BeginTransaction())
            {
                string[,] accounts =
                {
                    { "Cash",        "Cash", "5000" },
                    { "Main Bank",   "Bank", "50000" },
                    { "Credit Card", "Card", "0" }
                };
                for (int i = 0; i < accounts.GetLength(0); i++)
                {
                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.Transaction = transaction;
                        cmd.CommandText =
                            "INSERT INTO Accounts (Name, Type, OpeningBalance) VALUES ($n, $t, $b);";
                        cmd.Parameters.AddWithValue("$n", accounts[i, 0]);
                        cmd.Parameters.AddWithValue("$t", accounts[i, 1]);
                        cmd.Parameters.AddWithValue("$b", double.Parse(accounts[i, 2]));
                        cmd.ExecuteNonQuery();
                    }
                }

                string[,] categories =
                {
                    { "Salary",        "Income" },
                    { "Freelance",     "Income" },
                    { "Interest",      "Income" },
                    { "Groceries",     "Expense" },
                    { "Rent",          "Expense" },
                    { "Utilities",     "Expense" },
                    { "Transport",     "Expense" },
                    { "Dining Out",    "Expense" },
                    { "Entertainment", "Expense" }
                };
                for (int i = 0; i < categories.GetLength(0); i++)
                {
                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.Transaction = transaction;
                        cmd.CommandText = "INSERT INTO Categories (Name, Type) VALUES ($n, $t);";
                        cmd.Parameters.AddWithValue("$n", categories[i, 0]);
                        cmd.Parameters.AddWithValue("$t", categories[i, 1]);
                        cmd.ExecuteNonQuery();
                    }
                }

                AddSeedTxn(connection, transaction, "2026-01-01", 2, 1, 120000, "Income", "January salary");
                AddSeedTxn(connection, transaction, "2026-01-03", 1, 4, 8500, "Expense", "Weekly groceries");
                AddSeedTxn(connection, transaction, "2026-01-05", 2, 5, 35000, "Expense", "Apartment rent");
                AddSeedTxn(connection, transaction, "2026-01-12", 3, 8, 4200, "Expense", "Dinner with friends");
                AddSeedTxn(connection, transaction, "2026-02-01", 2, 1, 120000, "Income", "February salary");
                AddSeedTxn(connection, transaction, "2026-02-04", 1, 4, 9100, "Expense", "Groceries");
                AddSeedTxn(connection, transaction, "2026-02-06", 2, 6, 6400, "Expense", "Electricity bill");
                AddSeedTxn(connection, transaction, "2026-02-15", 2, 2, 30000, "Income", "Freelance project");
                AddSeedTxn(connection, transaction, "2026-02-20", 3, 9, 2500, "Expense", "Movie night");
                AddSeedTxn(connection, transaction, "2026-03-01", 2, 1, 120000, "Income", "March salary");
                AddSeedTxn(connection, transaction, "2026-03-03", 1, 7, 5600, "Expense", "Fuel");
                AddSeedTxn(connection, transaction, "2026-03-08", 2, 5, 35000, "Expense", "Apartment rent");

                transaction.Commit();
            }
        }

        private static void AddSeedTxn(SqliteConnection connection, SqliteTransaction transaction,
            string date, int accountId, int categoryId, double amount, string type, string note)
        {
            using (var cmd = connection.CreateCommand())
            {
                cmd.Transaction = transaction;
                cmd.CommandText =
                    "INSERT INTO Transactions (TxnDate, AccountId, CategoryId, Amount, Type, Note, CreatedAt) " +
                    "VALUES ($d, $a, $c, $amt, $type, $note, $created);";
                cmd.Parameters.AddWithValue("$d", date);
                cmd.Parameters.AddWithValue("$a", accountId);
                cmd.Parameters.AddWithValue("$c", categoryId);
                cmd.Parameters.AddWithValue("$amt", amount);
                cmd.Parameters.AddWithValue("$type", type);
                cmd.Parameters.AddWithValue("$note", note);
                cmd.Parameters.AddWithValue("$created", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.ExecuteNonQuery();
            }
        }
    }
}
