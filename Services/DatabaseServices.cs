using MauiAppCatalog.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;



namespace MauiAppCatalog.Services
{
    // Services/DatabaseService.cs
 
    public class DatabaseService : IDatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<List<Product>> GetProductsAsync()
        {
            var products = new List<Product>();

            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var query = "SELECT * FROM Products WHERE IsActive = true";

                using (var command = new MySqlCommand(query, connection))
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        products.Add(new Product
                        {
                            Id = reader.GetInt32("Id"),
                            Name = reader.GetString("Name"),
                            Description = reader.GetString("Description"),
                            Price = reader.GetDecimal("Price"),
                            StockQuantity = reader.GetInt32("StockQuantity"),
                            Category = reader.GetString("Category"),
                            ImageUrl = reader.GetString("ImageUrl"),
                            CreatedDate = reader.GetDateTime("CreatedDate"),
                            IsActive = reader.GetBoolean("IsActive")
                        });
                    }
                }
            }

            return products;
        }

        public async Task<Product> GetProductByIdAsync(int id)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var query = "SELECT * FROM Products WHERE Id = @Id AND IsActive = true";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new Product
                            {
                                Id = reader.GetInt32("Id"),
                                Name = reader.GetString("Name"),
                                Description = reader.GetString("Description"),
                                Price = reader.GetDecimal("Price"),
                                StockQuantity = reader.GetInt32("StockQuantity"),
                                Category = reader.GetString("Category"),
                                ImageUrl = reader.GetString("ImageUrl"),
                                CreatedDate = reader.GetDateTime("CreatedDate"),
                                IsActive = reader.GetBoolean("IsActive")
                            };
                        }
                    }
                }
            }

            return null;
        }

        public Task<List<Product>> GetProductsByCategoryAsync(string category)
        {
            throw new NotImplementedException();
        }

        public Task<int> AddProductAsync(Product product)
        {
            throw new NotImplementedException();
        }

        public Task<int> UpdateProductAsync(Product product)
        {
            throw new NotImplementedException();
        }

        public Task<int> DeleteProductAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<Category>> GetCategoriesAsync()
        {
            throw new NotImplementedException();
        }

        // Остальные методы реализуются аналогично
    }
}
