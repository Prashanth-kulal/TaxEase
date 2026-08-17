using System.Data;
using Microsoft.Data.SqlClient;

namespace TaxEase.Data
{
    /// <summary>
    /// DatabaseHelper wraps ADO.NET operations to execute stored procedures cleanly with parameters.
    /// Supports both non-transactional and transactional database operations.
    /// </summary>
    public class DatabaseHelper
    {
        private readonly string _connectionString;

        public DatabaseHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new InvalidOperationException("DefaultConnection string is missing in appsettings.json.");
        }

        /// <summary>
        /// Creates and returns an open SQL connection.
        /// Caller is responsible for disposing the connection or using it inside a using block.
        /// </summary>
        public SqlConnection GetConnection()
        {
            var connection = new SqlConnection(_connectionString);
            connection.Open();
            return connection;
        }

        /// <summary>
        /// Executes a Stored Procedure that returns a SqlDataReader for reading rows.
        /// </summary>
        public SqlDataReader ExecuteReader(SqlConnection connection, string procedureName, params SqlParameter[] parameters)
        {
            var command = new SqlCommand(procedureName, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            if (parameters != null && parameters.Length > 0)
            {
                command.Parameters.AddRange(parameters);
            }

            return command.ExecuteReader();
        }

        /// <summary>
        /// Executes a Stored Procedure and returns the first column of the first row (e.g. SCOPE_IDENTITY ID).
        /// </summary>
        public object ExecuteScalar(string procedureName, params SqlParameter[] parameters)
        {
            using var connection = GetConnection();
            using var command = new SqlCommand(procedureName, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            if (parameters != null && parameters.Length > 0)
            {
                command.Parameters.AddRange(parameters);
            }

            return command.ExecuteScalar();
        }

        /// <summary>
        /// Executes a Stored Procedure within an explicit SqlTransaction (used for Atomic Invoice Creation).
        /// </summary>
        public object ExecuteScalarTransactional(SqlConnection connection, SqlTransaction transaction, string procedureName, params SqlParameter[] parameters)
        {
            using var command = new SqlCommand(procedureName, connection, transaction)
            {
                CommandType = CommandType.StoredProcedure
            };

            if (parameters != null && parameters.Length > 0)
            {
                command.Parameters.AddRange(parameters);
            }

            return command.ExecuteScalar();
        }

        /// <summary>
        /// Executes a Stored Procedure that performs an INSERT, UPDATE, or DELETE without returning a dataset.
        /// </summary>
        public int ExecuteNonQuery(string procedureName, params SqlParameter[] parameters)
        {
            using var connection = GetConnection();
            using var command = new SqlCommand(procedureName, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            if (parameters != null && parameters.Length > 0)
            {
                command.Parameters.AddRange(parameters);
            }

            return command.ExecuteNonQuery();
        }

        /// <summary>
        /// Executes a Stored Procedure within an explicit SqlTransaction.
        /// </summary>
        public int ExecuteNonQueryTransactional(SqlConnection connection, SqlTransaction transaction, string procedureName, params SqlParameter[] parameters)
        {
            using var command = new SqlCommand(procedureName, connection, transaction)
            {
                CommandType = CommandType.StoredProcedure
            };

            if (parameters != null && parameters.Length > 0)
            {
                command.Parameters.AddRange(parameters);
            }

            return command.ExecuteNonQuery();
        }
    }
}
