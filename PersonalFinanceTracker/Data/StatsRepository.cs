using System;
using System.Collections.Generic;

namespace PersonalFinanceTracker.Data
{
    public class StatsRepository
    {
        public int CountTransactions()
        {
            return ScalarInt("SELECT COUNT(*) FROM Transactions;");
        }

        public decimal TotalByType(string type)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT IFNULL(SUM(Amount), 0) FROM Transactions WHERE Type = $t;";
                cmd.Parameters.AddWithValue("$t", type);
                return (decimal)Convert.ToDouble(cmd.ExecuteScalar());
            }
        }

        public decimal NetBalance()
        {
            return TotalByType("Income") - TotalByType("Expense");
        }

        public Dictionary<string, double> ExpensesByCategory()
        {
            var data = new Dictionary<string, double>();
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT c.Name, SUM(t.Amount) FROM Transactions t " +
                    "JOIN Categories c ON c.Id = t.CategoryId " +
                    "WHERE t.Type = 'Expense' GROUP BY c.Name ORDER BY SUM(t.Amount) DESC;";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        data[reader.GetString(0)] = Convert.ToDouble(reader.GetValue(1));
                }
            }
            return data;
        }

        public Dictionary<string, double> ExpensesByMonth()
        {
            var data = new Dictionary<string, double>();
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT substr(TxnDate, 1, 7) AS M, SUM(Amount) FROM Transactions " +
                    "WHERE Type = 'Expense' GROUP BY M ORDER BY M;";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        data[reader.GetString(0)] = Convert.ToDouble(reader.GetValue(1));
                }
            }
            return data;
        }

        public Dictionary<string, double> NetByMonth()
        {
            var data = new Dictionary<string, double>();
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT substr(TxnDate, 1, 7) AS M, " +
                    "SUM(CASE WHEN Type = 'Income' THEN Amount ELSE -Amount END) " +
                    "FROM Transactions GROUP BY M ORDER BY M;";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        data[reader.GetString(0)] = Convert.ToDouble(reader.GetValue(1));
                }
            }
            return data;
        }

        private int ScalarInt(string sql)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = sql;
                return (int)(long)cmd.ExecuteScalar();
            }
        }
    }
}
