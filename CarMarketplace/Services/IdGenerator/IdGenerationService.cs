using CarMarketplace.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CarMarketplace.Services.IdGenerator
{
    public class IdGenerationService : IIdGenerationService
    {
        private readonly CarDbContext _context;

        public IdGenerationService(CarDbContext context) 
        { 
            _context = context;
        }


        public async Task<int> GetNextIdAsync(string tableName, string idColumnName)
        {
            if (string.IsNullOrWhiteSpace(tableName) || string.IsNullOrWhiteSpace(idColumnName))
            {
                throw new ArgumentException("Table name and ID column name cannot be empty!");
            }
            try
            {
                var connect = _context.Database.GetDbConnection();

                if (connect.State != System.Data.ConnectionState.Open)
                {
                    await connect.OpenAsync();
                }

                using var command = connect.CreateCommand();

                command.CommandText = $@"
                    SELECT ISNULL(MAX([{idColumnName}]), 0) + 1
                    FROM [{tableName}]
                ";

                var result = await command.ExecuteScalarAsync();

                if (result == null || !int.TryParse(result.ToString(), out int nextId) || nextId <= 0)
                {
                    throw new Exception("Could not determine next ID from table!");
                }

                return nextId;
            }
            catch (SqlException sqlEx)
            {
                throw new Exception($"SQL error while reading max ID from '{tableName}': {sqlEx.Message}", sqlEx);
            }
            catch (Exception ex) 
            {
                throw new Exception($"Error determining next ID from '{tableName}': {ex.Message}", ex);
            }
        }
    }
}
