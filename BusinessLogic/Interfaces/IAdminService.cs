using System.Threading.Tasks;

namespace VaultTrack.BusinessLogic.Interfaces
{
    public interface IAdminService
    {
        Task<object[]> GetAllUsers(int page = 1, int pageSize = 50);
        Task BanUser(string userId, object? payload);
        Task UnbanUser(string userId);
    }
}
