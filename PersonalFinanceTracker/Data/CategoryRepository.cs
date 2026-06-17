using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using PersonalFinanceTracker.Models;

namespace PersonalFinanceTracker.Data
{
    public class CategoryRepository
    {
        public List<Category> GetAll()
        {
            var categories = new List<Category>();
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, Name, Type FROM Categories ORDER BY Type, Name;";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        categories.Add(Map(reader));
                }
            }
            return categories;
        }

        public int Insert(Category category)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText =
                    "INSERT INTO Categories (Name, Type) VALUES ($n, $t); SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("$n", category.Name);
                cmd.Parameters.AddWithValue("$t", category.Type);
                return (int)(long)cmd.ExecuteScalar();
            }
        }

        public void Update(Category category)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "UPDATE Categories SET Name = $n, Type = $t WHERE Id = $id;";
                cmd.Parameters.AddWithValue("$n", category.Name);
                cmd.Parameters.AddWithValue("$t", category.Type);
                cmd.Parameters.AddWithValue("$id", category.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var connection = DatabaseHelper.GetConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Categories WHERE Id = $id;";
                cmd.Parameters.AddWithValue("$id", id);
                cmd.ExecuteNonQuery();
            }
        }

        private static Category Map(SqliteDataReader reader)
        {
            return new Category
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Type = reader.GetString(2)
            };
        }
    }
}
