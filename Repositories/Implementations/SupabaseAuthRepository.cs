namespace VaultTrack.Repositories.Implementations
{
    using System;
    using System.Threading.Tasks;
    using Supabase.Gotrue;
    using VaultTrack.Repositories.Interfaces;
    using VaultTrack.Repositories.Services;

    public class SupabaseAuthRepository : IAuthRepository
    {
        private readonly ISupabaseService _supabase;

        public SupabaseAuthRepository(ISupabaseService supabase)
        {
            _supabase = supabase ?? throw new ArgumentNullException(nameof(supabase));
        }

        public async Task<Session?> SignIn(string email, string password)
        {
            return await _supabase.SignIn(email, password);
        }

        public async Task<User?> SignUp(string email, string password)
        {
            return await _supabase.SignUp(email, password);
        }

        public async Task SignOut()
        {
            await _supabase.AuthClient.Auth.SignOut();
        }

        public async Task<bool> ResetPassword(string email)
        {
            return await _supabase.ResetPassword(email);
        }

        public string? GetCurrentUserId()
        {
            return _supabase.AuthClient?.Auth?.CurrentUser?.Id;
        }
    }
}
