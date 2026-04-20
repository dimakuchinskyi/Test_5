using System.Threading.Tasks;
using VaultTrack.BusinessLogic.Interfaces;

namespace VaultTrack.Controllers
{
    public class AdminController
    {
        private readonly IAdminService _service;

        public AdminController(IAdminService service)
        {
            _service = service;
        }

        // GET api/admin/users
        public Task<object[]> GetAllUsers(int page = 1, int pageSize = 50) => _service.GetAllUsers(page, pageSize);

        // POST api/admin/users/{userId}/ban
        public Task BanUser(string userId, object? payload) => _service.BanUser(userId, payload);

        // POST api/admin/users/{userId}/unban
        public Task UnbanUser(string userId) => _service.UnbanUser(userId);
    }
}
