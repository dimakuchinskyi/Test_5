namespace VaultTrack.Repositories.Interfaces
{
    using System.Threading.Tasks;
    using VaultTrack.Domains.Entities;

    public interface IUserBalanceRepository
    {
        Task<UserBalance?> GetByUserAsync(string userId);
        Task UpsertAsync(UserBalance userBalance);
    }
}
