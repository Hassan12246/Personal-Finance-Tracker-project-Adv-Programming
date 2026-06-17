using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using PersonalFinanceTracker.Models;

namespace PersonalFinanceTracker.Data
{
    public class TransactionRepository
    {
        private const string DateFormat = "yyyy-MM-dd";

        private const string ViewSelect =
            "SELECT t.Id, t.TxnDate, a.Name, c.Name, t.Type, t.Amount, t.Note " +
            "FROM Transactions t " +
            "JOIN Accounts a   ON a.Id = t.AccountId " +
            "JOIN Categories c ON c.Id = t.CategoryId " +
            "ORDER BY t.TxnDate DESC, t.Id DESC;";

        public List<TransactionView> GetAllView()
        {
            var list = new List<TransactionView>();
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = ViewSelect;
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(MapView(reader));
                }
            }
            return list;
        }

        public async Task<List<TransactionView>> GetAllViewAsync()
        {
            var list = new List<TransactionView>();
            using (var connection = new SqliteConnection(DatabaseHelper.ConnectionStringValue))
            {
                await connection.OpenAsync();
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = ViewSelect;
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                            list.Add(MapView((SqliteDataReader)reader));
                    }
                }
            }
            return list;
        }

        public Transaction GetById(int id)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT Id, TxnDate, AccountId, CategoryId, Amount, Type, Note, CreatedAt " +
                    "FROM Transactions WHERE Id = $id;";
                cmd.Parameters.AddWithValue("$id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return MapTxn(reader);
                }
            }
            return null;
        }

        public int Insert(Transaction txn)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText =
                    "INSERT INTO Transactions (TxnDate, AccountId, CategoryId, Amount, Type, Note, CreatedAt) " +
                    "VALUES ($d, $a, $c, $amt, $type, $note, $created); SELECT last_insert_rowid();";
                AddParams(cmd, txn);
                cmd.Parameters.AddWithValue("$created", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                return (int)(long)cmd.ExecuteScalar();
            }
        }

        public void Update(Transaction txn)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText =
                    "UPDATE Transactions SET TxnDate = $d, AccountId = $a, CategoryId = $c, " +
                    "Amount = $amt, Type = $type, Note = $note WHERE Id = $id;";
                AddParams(cmd, txn);
                cmd.Parameters.AddWithValue("$id", txn.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Transactions WHERE Id = $id;";
                cmd.Parameters.AddWithValue("$id", id);
                cmd.ExecuteNonQuery();
            }
        }

        private void AddParams(SqliteCommand cmd, Transaction t)
        {
            cmd.Parameters.AddWithValue("$d", t.TxnDate.ToString(DateFormat));
            cmd.Parameters.AddWithValue("$a", t.AccountId);
            cmd.Parameters.AddWithValue("$c", t.CategoryId);
            cmd.Parameters.AddWithValue("$amt", (double)t.Amount);
            cmd.Parameters.AddWithValue("$type", t.Type);
            cmd.Parameters.AddWithValue("$note", (object)t.Note ?? "");
        }

        private static Transaction MapTxn(SqliteDataReader reader)
        {
            return new Transaction
            {
                Id = reader.GetInt32(0),
                TxnDate = DateTime.Parse(reader.GetString(1)),
                AccountId = reader.GetInt32(2),
                CategoryId = reader.GetInt32(3),
                Amount = (decimal)reader.GetDouble(4),
                Type = reader.GetString(5),
                Note = reader.IsDBNull(6) ? "" : reader.GetString(6),
                CreatedAt = DateTime.Parse(reader.GetString(7))
            };
        }

        private static TransactionView MapView(SqliteDataReader reader)
        {
            return new TransactionView
            {
                Id = reader.GetInt32(0),
                TxnDate = DateTime.Parse(reader.GetString(1)),
                AccountName = reader.GetString(2),
                CategoryName = reader.GetString(3),
                Type = reader.GetString(4),
                Amount = (decimal)reader.GetDouble(5),
                Note = reader.IsDBNull(6) ? "" : reader.GetString(6)
            };
        }
    }
}
