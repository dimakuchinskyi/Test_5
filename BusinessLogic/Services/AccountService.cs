using System;
using System.Threading.Tasks;
using VaultTrack.BusinessLogic.Interfaces;
using VaultTrack.Domains.ViewModels;
using VaultTrack.Repositories.Interfaces;
using VaultTrack.Domains.Entities;

namespace VaultTrack.BusinessLogic.Services
{
    public class AccountService : IAccountService
    {
        private readonly IAuthRepository _authRepo;
        private readonly IUserBalanceRepository _balanceRepo;

        public AccountService(IAuthRepository authRepo, IUserBalanceRepository balanceRepo)
        {
            _authRepo = authRepo ?? throw new ArgumentNullException(nameof(authRepo));
            _balanceRepo = balanceRepo ?? throw new ArgumentNullException(nameof(balanceRepo));
        }

        public async Task<LoginResponseVm> Login(LoginRequestVm model)
        {
            var session = await _authRepo.SignIn(model.Email, model.Password);
            if (session == null)
                throw new Exception("Invalid credentials");

            return new LoginResponseVm
            {
                Token = session.AccessToken ?? string.Empty,
                UserId = session.User?.Id.ToString() ?? string.Empty,
                Roles = Array.Empty<string>()
            };
        }

        public async Task<LoginResponseVm> Register(RegisterRequestVm model)
        {
            var user = await _authRepo.SignUp(model.Email, model.Password);
            if (user == null) throw new Exception("Could not register user");

            Guid parsedUserId;
            if (!Guid.TryParse(user.Id.ToString(), out parsedUserId))
            {
                throw new Exception("Некорректний формат ідентифікатора користувача від провайдера");
            }

            await _balanceRepo.UpsertAsync(new UserBalance
            {
                UserId = parsedUserId,
                BalanceAmount = 0m
            });

            return new LoginResponseVm
            {
                Token = string.Empty,
                UserId = user.Id.ToString(),
                Roles = Array.Empty<string>()
            };
        }

        public async Task<UserProfileVm> GetProfile(string userId)
        {
            var ub = await _balanceRepo.GetByUserAsync(userId);
            return new UserProfileVm
            {
                UserId = userId,
                Email = string.Empty,
                DisplayName = string.Empty,
                AvatarUrl = null
            };
        }

        public async Task<UserProfileVm> UpdateProfile(string userId, UpdateUserVm model)
        {
            return new UserProfileVm
            {
                UserId = userId,
                Email = string.Empty,
                DisplayName = model.DisplayName ?? string.Empty,
                AvatarUrl = model.AvatarUrl
            };
        }
    }
}
