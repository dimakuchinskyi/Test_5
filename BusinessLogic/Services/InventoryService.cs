using System;
using System.Linq;
using System.Threading.Tasks;
using VaultTrack.BusinessLogic.Interfaces;
using VaultTrack.Domains.ViewModels;
using VaultTrack.Repositories.Services;

namespace VaultTrack.BusinessLogic.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly ISupabaseService _repo;

        public InventoryService(ISupabaseService repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        public async Task<InventoryItemVm[]> GetInventory(string userId, PaginationVm? paging)
        {
            // Псевдореализация: Supabase не имеет отдельного inventory API в текущем коде,
            // поэтому возвращаем пустой набор (или можно расширить ISupabaseService для работы с inventory таблицей)
            await Task.CompletedTask;
            return Array.Empty<InventoryItemVm>();
        }

        public async Task<InventoryItemVm> AddToInventory(string userId, CreateItemVm item)
        {
            // Простая реализация: создаём InventoryItemVm на основе входных данных
            await Task.CompletedTask;
            return new InventoryItemVm
            {
                InventoryItemId = Guid.NewGuid().ToString(),
                UserId = userId,
                ItemId = Guid.NewGuid().ToString(),
                Quantity = 1
            };
        }

        public async Task RemoveFromInventory(string userId, InventoryItemVm item)
        {
            await Task.CompletedTask;
            // В реальной реализации уменьшать количество/удалять запись в БД
        }
    }
}
