using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using TodoApi.Model;

namespace TodoApi.Data
{
    public class TaskRepository
    {
        private readonly string _connectionString;

        public TaskRepository(string dbPath = "todo.db")
        {
            _connectionString = $"Data Source={dbPath}";
            EnsureDatabase();
        }

        private void EnsureDatabase()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var tableCmd = connection.CreateCommand();
            tableCmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS TodoItems (
                    Id TEXT PRIMARY KEY,
                    Title TEXT NOT NULL,
                    Description TEXT,
                    IsCompleted INTEGER NOT NULL,
                    DueDate TEXT NOT NULL
                );";
            tableCmd.ExecuteNonQuery();
        }

        private bool IsValid(TaskItem item)
        {
            if (item == null) return false;
            if (string.IsNullOrWhiteSpace(item.Title)) return false;
            if (item.DueDate == default) return false;
            return true;
        }

        public IEnumerable<TaskItem> GetAll()
        {
            var items = new List<TaskItem>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM TodoItems";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                items.Add(new TaskItem
                {
                    Id = Guid.Parse(reader.GetString(0)),
                    Title = reader.GetString(1),
                    Description = reader.GetString(2),
                    IsCompleted = reader.GetInt32(3) == 1,
                    DueDate = DateTime.Parse(reader.GetString(4))
                });
            }

            return items;
        }

        public TaskItem? GetById(Guid id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM TodoItems WHERE Id = $id";
            command.Parameters.AddWithValue("$id", id.ToString());

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return new TaskItem
                {
                    Id = Guid.Parse(reader.GetString(0)),
                    Title = reader.GetString(1),
                    Description = reader.GetString(2),
                    IsCompleted = reader.GetInt32(3) == 1,
                    DueDate = DateTime.Parse(reader.GetString(4))
                };
            }

            return null;
        }

        public bool Create(TaskItem item)
        {
            if (!IsValid(item))
                return false;

            if (item.Id == Guid.Empty)
                item.Id = Guid.NewGuid();

            try
            {
                using var connection = new SqliteConnection(_connectionString);
                connection.Open();

                var command = connection.CreateCommand();
                command.CommandText = @"
            INSERT INTO TodoItems (Id, Title, Description, IsCompleted, DueDate)
            VALUES ($id, $title, $description, $isCompleted, $dueDate)";
                command.Parameters.AddWithValue("$id", item.Id.ToString());
                command.Parameters.AddWithValue("$title", item.Title);
                command.Parameters.AddWithValue("$description", item.Description ?? "");
                command.Parameters.AddWithValue("$isCompleted", item.IsCompleted ? 1 : 0);
                command.Parameters.AddWithValue("$dueDate", item.DueDate.ToString("o")); // ISO 8601 format

                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0; // ✅ explicitly check that something was inserted
            }
            catch
            {
                return false; // ✅ any failure returns false
            }
        }

        public bool Update(TaskItem item)
        {
            if (!IsValid(item)) return false;

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            try
            {
                var command = connection.CreateCommand();
                command.CommandText = @"
                    UPDATE TodoItems
                    SET Title = $title,
                        Description = $description,
                        IsCompleted = $isCompleted,
                        DueDate = $dueDate
                    WHERE Id = $id";
                command.Parameters.AddWithValue("$id", item.Id.ToString());
                command.Parameters.AddWithValue("$title", item.Title);
                command.Parameters.AddWithValue("$description", item.Description ?? "");
                command.Parameters.AddWithValue("$isCompleted", item.IsCompleted ? 1 : 0);
                command.Parameters.AddWithValue("$dueDate", item.DueDate.ToString("o"));

                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool Delete(Guid id)
        {
            if (id == Guid.Empty) return false;

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            try
            {
                var command = connection.CreateCommand();
                command.CommandText = "DELETE FROM TodoItems WHERE Id = $id";
                command.Parameters.AddWithValue("$id", id.ToString());

                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
