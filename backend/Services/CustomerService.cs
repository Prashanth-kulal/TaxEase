using Microsoft.Data.SqlClient;

using TaxEase.Data;
using TaxEase.Models;

namespace TaxEase.Services
{
    public class CustomerService
    {
        private readonly DatabaseHelper _dbHelper;

        public CustomerService(DatabaseHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public List<Customer> GetCustomers(string? search = null)
        {
            var customers = new List<Customer>();
            using var connection = _dbHelper.GetConnection();
            var parameters = new[]
            {
                new SqlParameter("@Search", (object?)search ?? DBNull.Value)
            };

            using var reader = _dbHelper.ExecuteReader(connection, "sp_GetCustomers", parameters);
            while (reader.Read())
            {
                customers.Add(new Customer
                {
                    CustomerId = Convert.ToInt32(reader["CustomerId"]),
                    CustomerName = reader["CustomerName"].ToString() ?? string.Empty,
                    Phone = reader["Phone"].ToString() ?? string.Empty,
                    Email = reader["Email"] != DBNull.Value ? reader["Email"].ToString() : null,
                    Address = reader["Address"] != DBNull.Value ? reader["Address"].ToString() : null,
                    GSTIN = reader["GSTIN"] != DBNull.Value ? reader["GSTIN"].ToString() : null,
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                });
            }

            return customers;
        }

        public Customer? GetCustomerById(int customerId)
        {
            using var connection = _dbHelper.GetConnection();
            var parameters = new[]
            {
                new SqlParameter("@CustomerId", customerId)
            };

            using var reader = _dbHelper.ExecuteReader(connection, "sp_GetCustomerById", parameters);
            if (reader.Read())
            {
                return new Customer
                {
                    CustomerId = Convert.ToInt32(reader["CustomerId"]),
                    CustomerName = reader["CustomerName"].ToString() ?? string.Empty,
                    Phone = reader["Phone"].ToString() ?? string.Empty,
                    Email = reader["Email"] != DBNull.Value ? reader["Email"].ToString() : null,
                    Address = reader["Address"] != DBNull.Value ? reader["Address"].ToString() : null,
                    GSTIN = reader["GSTIN"] != DBNull.Value ? reader["GSTIN"].ToString() : null,
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                };
            }

            return null;
        }

        public int AddCustomer(Customer customer)
        {
            var parameters = new[]
            {
                new SqlParameter("@CustomerName", customer.CustomerName),
                new SqlParameter("@Phone", customer.Phone),
                new SqlParameter("@Email", (object?)customer.Email ?? DBNull.Value),
                new SqlParameter("@Address", (object?)customer.Address ?? DBNull.Value),
                new SqlParameter("@GSTIN", (object?)customer.GSTIN ?? DBNull.Value)
            };

            var result = _dbHelper.ExecuteScalar("sp_AddCustomer", parameters);
            return Convert.ToInt32(result);
        }

        public bool UpdateCustomer(Customer customer)
        {
            var parameters = new[]
            {
                new SqlParameter("@CustomerId", customer.CustomerId),
                new SqlParameter("@CustomerName", customer.CustomerName),
                new SqlParameter("@Phone", customer.Phone),
                new SqlParameter("@Email", (object?)customer.Email ?? DBNull.Value),
                new SqlParameter("@Address", (object?)customer.Address ?? DBNull.Value),
                new SqlParameter("@GSTIN", (object?)customer.GSTIN ?? DBNull.Value)
            };

            var rowsAffected = _dbHelper.ExecuteNonQuery("sp_UpdateCustomer", parameters);
            return rowsAffected > 0;
        }

        public bool DeleteCustomer(int customerId)
        {
            var parameters = new[]
            {
                new SqlParameter("@CustomerId", customerId)
            };

            var rowsAffected = _dbHelper.ExecuteNonQuery("sp_DeleteCustomer", parameters);
            return rowsAffected > 0;
        }
    }
}
