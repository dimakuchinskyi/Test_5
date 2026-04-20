using System.Collections.Generic;
using System.Threading.Tasks;
using VaultTrack.Domains.Entities;

namespace VaultTrack.BusinessLogic.Interfaces
{
    public interface ITransactionService
    {
        Task<List<Transaction>> GetAllTransactions(string userId);
        decimal GetCurrentBalance(IEnumerable<Transaction> transactions);
        Task AddTransaction(Transaction transaction);
        Task<Transaction?> UpdateTransaction(Transaction transaction);
        Task DeleteTransaction(int id);
    }
}
