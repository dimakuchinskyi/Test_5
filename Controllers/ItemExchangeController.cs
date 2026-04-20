using System.Threading.Tasks;
using VaultTrack.BusinessLogic.Interfaces;
using VaultTrack.Domains.ViewModels;

namespace VaultTrack.Controllers
{
    public class ItemExchangeController
    {
        private readonly IItemExchangeService _service;

        public ItemExchangeController(IItemExchangeService service)
        {
            _service = service;
        }

        // POST api/itemexchange/items
        public Task<ItemVm> CreateItem(CreateItemVm model) => _service.CreateItem(model);

        // GET api/itemexchange/items
        public Task<ItemVm[]> ListItems(SearchItemsVm query) => _service.ListItems(query);

        // POST api/itemexchange/exchange/propose
        public Task<ExchangeResponseVm> ProposeExchange(ExchangeRequestVm model) => _service.ProposeExchange(model);

        // POST api/itemexchange/exchange/{exchangeId}/accept
        public Task<ExchangeResponseVm> AcceptExchange(string exchangeId) => _service.AcceptExchange(exchangeId);

        // POST api/itemexchange/exchange/{exchangeId}/cancel
        public Task CancelExchange(string exchangeId) => _service.CancelExchange(exchangeId);
    }
}
