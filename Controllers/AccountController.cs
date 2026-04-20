using System.Threading.Tasks;
using VaultTrack.BusinessLogic.Interfaces;
using VaultTrack.Domains.ViewModels;

namespace VaultTrack.Controllers
{
    // Простой класс-контроллер: теперь использует IAccountService
    public class AccountController
    {
        private readonly IAccountService _service;

        public AccountController(IAccountService service)
        {
            _service = service;
        }

        // POST api/account/login
        public Task<LoginResponseVm> Login(LoginRequestVm model) => _service.Login(model);

        // POST api/account/register
        public Task<LoginResponseVm> Register(RegisterRequestVm model) => _service.Register(model);

        // GET api/account/{userId}
        public Task<UserProfileVm> GetProfile(string userId) => _service.GetProfile(userId);

        // PUT api/account/{userId}
        public Task<UserProfileVm> UpdateProfile(string userId, UpdateUserVm model) => _service.UpdateProfile(userId, model);
    }
}
