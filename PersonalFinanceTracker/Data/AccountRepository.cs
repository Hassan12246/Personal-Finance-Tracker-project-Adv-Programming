using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using PersonalFinanceTracker.Models;

namespace PersonalFinanceTracker.Data
{
    public class AccountRepository
    {
        public List<Account> GetAll()
        {
            var accounts = new List<Account>();
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, Name, Type, OpeningBalance FROM Accounts ORDER BY Name;";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        accounts.Add(Map(reader));
                }
            }
            return accounts;
        }

        public int Insert(Account account)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText =
                    "INSERT INTO Accounts (Name, Type, OpeningBalance) VALUES ($n, $t, $b); " +
                    "SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("$n", account.Name);
                cmd.Parameters.AddWithValue("$t", account.Type);
                cmd.Parameters.AddWithValue("$b", (double)account.OpeningBalance);
                return (int)(long)cmd.ExecuteScalar();
            }
        }

        public void Update(Account account)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText =
                    "UPDATE Accounts SET Name = $n, Type = $t, OpeningBalance = $b WHERE Id = $id;";
                cmd.Parameters.AddWithValue("$n", account.Name);
                cmd.Parameters.AddWithValue("$t", account.Type);
                cmd.Parameters.AddWithValue("$b", (double)account.OpeningBalance);
                cmd.Parameters.AddWithValue("$id", account.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Accounts WHERE Id = $id;";
                cmd.Parameters.AddWithValue("$id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public bool NameExists(string name, int excludeId)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM Accounts WHERE Name = $n AND Id <> $id;";
                cmd.Parameters.AddWithValue("$n", name);
                cmd.Parameters.AddWithValue("$id", excludeId);
                return (long)cmd.ExecuteScalar() > 0;
            }
        }

        private static Account Map(SqliteDataReader reader)
        {
            return new Account
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Type = reader.GetString(2),
                OpeningBalance = (decimal)reader.GetDouble(3)
            };
        }
    }
}
