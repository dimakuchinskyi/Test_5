using System.Threading.Tasks;
using VaultTrack.Domains.ViewModels;

namespace VaultTrack.BusinessLogic.Interfaces
{
    public interface IInventoryService
    {
        Task<InventoryItemVm[]> GetInventory(string userId, PaginationVm? paging);
        Task<InventoryItemVm> AddToInventory(string userId, CreateItemVm item);
        Task RemoveFromInventory(string userId, InventoryItemVm item);
    }
}
