using Microsoft.Data.SqlClient;

using TaxEase.Data;
using TaxEase.Models;

namespace TaxEase.Services
{
    public class ProductService
    {
        private readonly DatabaseHelper _dbHelper;

        public ProductService(DatabaseHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public List<Product> GetProducts(string? search = null, decimal? gstFilter = null)
        {
            var products = new List<Product>();
            using var connection = _dbHelper.GetConnection();
            var parameters = new[]
            {
                new SqlParameter("@Search", (object?)search ?? DBNull.Value),
                new SqlParameter("@GSTFilter", (object?)gstFilter ?? DBNull.Value)
            };

            using var reader = _dbHelper.ExecuteReader(connection, "sp_GetProducts", parameters);
            while (reader.Read())
            {
                products.Add(new Product
                {
                    ProductId = Convert.ToInt32(reader["ProductId"]),
                    ProductName = reader["ProductName"].ToString() ?? string.Empty,
                    Description = reader["Description"] != DBNull.Value ? reader["Description"].ToString() : null,
                    HSNCode = reader["HSNCode"].ToString() ?? string.Empty,
                    Price = Convert.ToDecimal(reader["Price"]),
                    GSTPercentage = Convert.ToDecimal(reader["GSTPercentage"]),
                    StockQuantity = Convert.ToInt32(reader["StockQuantity"]),
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                });
            }

            return products;
        }

        public Product? GetProductById(int productId)
        {
            using var connection = _dbHelper.GetConnection();
            var parameters = new[]
            {
                new SqlParameter("@ProductId", productId)
            };

            using var reader = _dbHelper.ExecuteReader(connection, "sp_GetProductById", parameters);
            if (reader.Read())
            {
                return new Product
                {
                    ProductId = Convert.ToInt32(reader["ProductId"]),
                    ProductName = reader["ProductName"].ToString() ?? string.Empty,
                    Description = reader["Description"] != DBNull.Value ? reader["Description"].ToString() : null,
                    HSNCode = reader["HSNCode"].ToString() ?? string.Empty,
                    Price = Convert.ToDecimal(reader["Price"]),
                    GSTPercentage = Convert.ToDecimal(reader["GSTPercentage"]),
                    StockQuantity = Convert.ToInt32(reader["StockQuantity"]),
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                };
            }

            return null;
        }

        public int AddProduct(Product product)
        {
            var parameters = new[]
            {
                new SqlParameter("@ProductName", product.ProductName),
                new SqlParameter("@Description", (object?)product.Description ?? DBNull.Value),
                new SqlParameter("@HSNCode", product.HSNCode),
                new SqlParameter("@Price", product.Price),
                new SqlParameter("@GSTPercentage", product.GSTPercentage),
                new SqlParameter("@StockQuantity", product.StockQuantity)
            };

            var result = _dbHelper.ExecuteScalar("sp_AddProduct", parameters);
            return Convert.ToInt32(result);
        }

        public bool UpdateProduct(Product product)
        {
            var parameters = new[]
            {
                new SqlParameter("@ProductId", product.ProductId),
                new SqlParameter("@ProductName", product.ProductName),
                new SqlParameter("@Description", (object?)product.Description ?? DBNull.Value),
                new SqlParameter("@HSNCode", product.HSNCode),
                new SqlParameter("@Price", product.Price),
                new SqlParameter("@GSTPercentage", product.GSTPercentage),
                new SqlParameter("@StockQuantity", product.StockQuantity)
            };

            var rowsAffected = _dbHelper.ExecuteNonQuery("sp_UpdateProduct", parameters);
            return rowsAffected > 0;
        }

        public bool DeleteProduct(int productId)
        {
            var parameters = new[]
            {
                new SqlParameter("@ProductId", productId)
            };

            var rowsAffected = _dbHelper.ExecuteNonQuery("sp_DeleteProduct", parameters);
            return rowsAffected > 0;
        }
    }
}
