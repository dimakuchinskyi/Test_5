using System.Threading.Tasks;
using VaultTrack.Domains.ViewModels;

namespace VaultTrack.BusinessLogic.Interfaces
{
    public interface IAccountService
    {
        Task<LoginResponseVm> Login(LoginRequestVm model);
        Task<LoginResponseVm> Register(RegisterRequestVm model);
        Task<UserProfileVm> GetProfile(string userId);
        Task<UserProfileVm> UpdateProfile(string userId, UpdateUserVm model);
    }
}
