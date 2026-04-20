using System;
using System.Threading.Tasks;
using VaultTrack.BusinessLogic.Interfaces;
using VaultTrack.Domains.ViewModels;
using VaultTrack.Repositories.Services;

namespace VaultTrack.BusinessLogic.Services
{
    public class ItemExchangeService : IItemExchangeService
    {
        private readonly ISupabaseService _repo;

        public ItemExchangeService(ISupabaseService repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        public async Task<ItemVm> CreateItem(CreateItemVm model)
        {
            await Task.CompletedTask;
            return new ItemVm
            {
                ItemId = Guid.NewGuid().ToString(),
                OwnerId = string.Empty,
                Title = model.Title,
                Description = model.Description,
                Value = model.Value
            };
        }

        public async Task<ItemVm[]> ListItems(SearchItemsVm query)
        {
            await Task.CompletedTask;
            return Array.Empty<ItemVm>();
        }

        public async Task<ExchangeResponseVm> ProposeExchange(ExchangeRequestVm model)
        {
            await Task.CompletedTask;
            return new ExchangeResponseVm
            {
                ExchangeId = Guid.NewGuid().ToString(),
                Status = "Pending"
            };
        }

        public async Task<ExchangeResponseVm> AcceptExchange(string exchangeId)
        {
            await Task.CompletedTask;
            return new ExchangeResponseVm
            {
                ExchangeId = exchangeId,
                Status = "Accepted"
            };
        }

        public async Task CancelExchange(string exchangeId)
        {
            await Task.CompletedTask;
        }
    }
}
