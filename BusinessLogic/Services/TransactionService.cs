using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VaultTrack.BusinessLogic.Interfaces;
using VaultTrack.Domains.Entities;
using VaultTrack.Repositories.Interfaces;

namespace VaultTrack.BusinessLogic.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _repo;
        private readonly IFinanceService _finance;

        public TransactionService(ITransactionRepository repo, IFinanceService finance)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _finance = finance ?? throw new ArgumentNullException(nameof(finance));
        }

        public async Task<List<Transaction>> GetAllTransactions(string userId)
        {
            return await _repo.GetByUserAsync(userId);
        }

        public decimal GetCurrentBalance(IEnumerable<Transaction> transactions)
        {
            return _finance.CalculateBalance(transactions);
        }

        public async Task AddTransaction(Transaction transaction)
        {
            if (transaction == null) throw new ArgumentNullException(nameof(transaction));
            await _repo.CreateAsync(transaction);
        }

        public async Task<Transaction?> UpdateTransaction(Transaction transaction)
        {
            if (transaction == null) throw new ArgumentNullException(nameof(transaction));
            return await _repo.UpdateAsync(transaction);
        }

        public async Task DeleteTransaction(int id)
        {
            await _repo.DeleteAsync(id);
        }
    }
}
