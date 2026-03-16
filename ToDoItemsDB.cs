using Microsoft.Data.SqlClient;

namespace Homework_3_11.Models
{
    public class ToDoItemsDB
    {
        private string _connectionString;

        public ToDoItemsDB(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<ToDoItem> GetNotCompleteItems()
        {
            var connection = new SqlConnection(_connectionString);
            var cmd = connection.CreateCommand();
            cmd.CommandText = @"SELECT * FROM Tasks t 
                                JOIN Categories c
                                ON t.CategoryId = c.Id
                                WHERE CompletedDate IS NULL";
            connection.Open();
            var reader = cmd.ExecuteReader();
            var items = new List<ToDoItem>();
            while (reader.Read())
            {
                items.Add(new ToDoItem
                {
                    Id = (int)reader["Id"],
                    Title = (string)reader["Title"],
                    DueDate = (DateTime)reader["DueDate"],
                    CompletedDate = reader.GetOrNull<DateTime?>("CompletedDate"),
                    CategoryId = (int)reader["CategoryId"],
                    CategoryName = (string)reader["Name"]
                });
            }
            return items;
        }

        public List<ToDoItem> GetCompletedItems()
        {
            var connection = new SqlConnection(_connectionString);
            var cmd = connection.CreateCommand();
            cmd.CommandText = @"SELECT * FROM Tasks t 
                                JOIN Categories c
                                ON t.CategoryId = c.Id
                                WHERE CompletedDate IS NOT NULL";
            connection.Open();
            var reader = cmd.ExecuteReader();
            var items = new List<ToDoItem>();
            while (reader.Read())
            {
                items.Add(new ToDoItem
                {
                    Id = (int)reader["Id"],
                    Title = (string)reader["Title"],
                    DueDate = (DateTime)reader["DueDate"],
                    CompletedDate = (DateTime)reader["CompletedDate"],
                    CategoryId = (int)reader["CategoryId"],
                    CategoryName = (string)reader["Name"]
                });
            }
            return items;
        }

        public Category GetCategoryById(int categoryId)
        {
            var connection = new SqlConnection(_connectionString);
            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT Name FROM Categories WHERE Id = @id";
            cmd.Parameters.AddWithValue("@id", categoryId);
            connection.Open();
            var reader = cmd.ExecuteReader();
            var category = new Category();
            while (reader.Read())
            {
                category = new Category
                {
                    Id = categoryId,
                    Name = (string)reader["Name"]
                };
            }
            return category;
        }

        public void MarkTaskCompleted(int id)
        {
            var connection = new SqlConnection(_connectionString);
            var cmd = connection.CreateCommand();
            cmd.CommandText = "UPDATE Tasks SET CompletedDate = @date WHERE Id = @id";
            cmd.Parameters.AddWithValue("@date", DateTime.Now);
            cmd.Parameters.AddWithValue("@id", id);
            connection.Open();
            cmd.ExecuteNonQuery();
        }

        public List<Category> GetCategories()
        {
            var connection = new SqlConnection(_connectionString);
            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM Categories";
            connection.Open();
            var reader = cmd.ExecuteReader();
            var categories = new List<Category>();
            while (reader.Read())
            {
                categories.Add(new Category
                {
                    Id = (int)reader["Id"],
                    Name = (string)reader["Name"]
                });
            }
            return categories;
        }

        public void UpdateCategoryName(Category category)
        {
            var connection = new SqlConnection(_connectionString);
            var cmd = connection.CreateCommand();
            cmd.CommandText = "UPDATE Categories SET Name = @name WHERE Id = @id";
            cmd.Parameters.AddWithValue("@name", category.Name);
            cmd.Parameters.AddWithValue("@id", category.Id);
            connection.Open();
            cmd.ExecuteNonQuery();
        }

        public void SaveNewCategory(string name)
        {
            var connection = new SqlConnection(_connectionString);
            var cmd = connection.CreateCommand();
            cmd.CommandText = "INSERT INTO Categories (Name) VALUES(@name)";
            cmd.Parameters.AddWithValue("@name", name);
            connection.Open();
            cmd.ExecuteNonQuery();
        }

        public void SaveNewItem(ToDoItem item)
        {
            var connection = new SqlConnection(_connectionString);
            var cmd = connection.CreateCommand();
            cmd.CommandText = @"INSERT INTO Tasks (Title, DueDate,CompletedDate, CategoryId)
                                VALUES(@title, @duedate, NULL, @categoryId)";
            cmd.Parameters.AddWithValue("@title", item.Title);
            cmd.Parameters.AddWithValue("@duedate", item.DueDate);
            cmd.Parameters.AddWithValue("@categoryId", item.CategoryId);
            connection.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
