namespace CarMarketplace.Services.IdGenerator
{
    public interface IIdGenerationService
    {
        Task<int> GetNextIdAsync(string tableName, string idColumnName);
    }
}
