namespace VaultTrack.Repositories.Implementations
{
    using System;
    using System.Threading.Tasks;
    using VaultTrack.Domains.Entities;
    using VaultTrack.Repositories.Services;
    using VaultTrack.Repositories.Interfaces;

    public class UserBalanceRepository : IUserBalanceRepository
    {
        private readonly ISupabaseService _supabase;

        public UserBalanceRepository(ISupabaseService supabase)
        {
            _supabase = supabase ?? throw new ArgumentNullException(nameof(supabase));
        }

        public async Task<UserBalance?> GetByUserAsync(string userId)
        {
            return await _supabase.GetUserBalance(userId);
        }

        public async Task UpsertAsync(UserBalance userBalance)
        {
            await _supabase.UpsertUserBalance(userBalance);
        }
    }
}
