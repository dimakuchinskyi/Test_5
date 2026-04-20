namespace VaultTrack.Repositories.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using VaultTrack.Domains.Entities;
    using VaultTrack.Repositories.Services;
    using VaultTrack.Repositories.Interfaces;

    public class TransactionRepository : ITransactionRepository
    {
        private readonly ISupabaseService _supabase;

        public TransactionRepository(ISupabaseService supabase)
        {
            _supabase = supabase ?? throw new ArgumentNullException(nameof(supabase));
        }

        public async Task<List<Transaction>> GetAllAsync()
        {
            var list = await _supabase.GetTransactions();
            return list ?? new List<Transaction>();
        }

        public async Task<List<Transaction>> GetByUserAsync(string userId)
        {
            var collection = await _supabase.GetTransactions(userId);
            return collection?.ToList() ?? new List<Transaction>();
        }

        public async Task<Transaction?> GetByIdAsync(int id)
        {
            var all = await _supabase.GetTransactions();
            return all?.FirstOrDefault(t => t.Id == id);
        }

        public async Task<Transaction> CreateAsync(Transaction transaction)
        {
            var added = await _supabase.AddTransaction(transaction);
            if (added == null) throw new Exception("Failed to create transaction");
            return added;
        }

        public async Task<Transaction?> UpdateAsync(Transaction transaction)
        {
            return await _supabase.UpdateTransaction(transaction);
        }

        public async Task DeleteAsync(int id)
        {
            await _supabase.DeleteTransaction(id);
        }
    }
}
