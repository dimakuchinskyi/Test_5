namespace VaultTrack.Repositories.Interfaces
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using VaultTrack.Domains.Entities;

    public interface ITransactionRepository
    {
        Task<List<Transaction>> GetAllAsync();
        Task<List<Transaction>> GetByUserAsync(string userId);
        Task<Transaction?> GetByIdAsync(int id);
        Task<Transaction> CreateAsync(Transaction transaction);
        Task<Transaction?> UpdateAsync(Transaction transaction);
        Task DeleteAsync(int id);
    }
}
