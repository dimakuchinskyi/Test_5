namespace VaultTrack.Repositories.Interfaces
{
    using System.Threading.Tasks;
    using Supabase.Gotrue;

    public interface IAuthRepository
    {
        Task<Session?> SignIn(string email, string password);
        Task<User?> SignUp(string email, string password);
        Task SignOut();
        Task<bool> ResetPassword(string email);
        string? GetCurrentUserId();
    }
}
