using System;
using System.Threading.Tasks;
using VaultTrack.BusinessLogic.Interfaces;
using VaultTrack.Repositories.Services;

namespace VaultTrack.BusinessLogic.Services
{
    public class AdminService : IAdminService
    {
        private readonly ISupabaseService _repo;

        public AdminService(ISupabaseService repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        public async Task<object[]> GetAllUsers(int page = 1, int pageSize = 50)
        {
            await Task.CompletedTask;
            return Array.Empty<object>();
        }

        public async Task BanUser(string userId, object? payload)
        {
            await Task.CompletedTask;
        }

        public async Task UnbanUser(string userId)
        {
            await Task.CompletedTask;
        }
    }
}
