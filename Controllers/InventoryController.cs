using System.Threading.Tasks;
using VaultTrack.BusinessLogic.Interfaces;
using VaultTrack.Domains.ViewModels;

namespace VaultTrack.Controllers
{
    public class InventoryController
    {
        private readonly IInventoryService _service;

        public InventoryController(IInventoryService service)
        {
            _service = service;
        }

        // GET api/inventory/user/{userId}
        public Task<InventoryItemVm[]> GetInventory(string userId, PaginationVm? paging) => _service.GetInventory(userId, paging);

        // POST api/inventory/user/{userId}/add
        public Task<InventoryItemVm> AddToInventory(string userId, CreateItemVm item) => _service.AddToInventory(userId, item);

        // POST api/inventory/user/{userId}/remove
        public Task RemoveFromInventory(string userId, InventoryItemVm item) => _service.RemoveFromInventory(userId, item);
    }
}
