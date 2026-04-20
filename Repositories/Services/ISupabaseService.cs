using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using VaultTrack.Domains.Entities;
using Supabase;

namespace VaultTrack.Repositories.Services
{
    public interface ISupabaseService
    {
        Supabase.Client AuthClient { get; }

        Task InitializeAsync();

        Task<Supabase.Gotrue.Session?> SignIn(string email, string password);
        Task<Supabase.Gotrue.User?> SignUp(string email, string password);

        Task<List<Transaction>> GetTransactions();
        Task<ObservableCollection<Transaction>> GetTransactions(string userId);

        Task<Transaction?> AddTransaction(Transaction transaction);
        Task<Transaction?> UpdateTransaction(Transaction transaction);
        Task DeleteTransaction(int transactionId);
        Task CreateTransaction(Transaction transaction);

        Task<bool> ResetPassword(string email);

        Task<UserBalance?> GetUserBalance(string userId);
        Task UpsertUserBalance(UserBalance userBalance);
    }
}
