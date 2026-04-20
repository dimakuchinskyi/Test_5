using System.Threading.Tasks;
using VaultTrack.Domains.ViewModels;

namespace VaultTrack.BusinessLogic.Interfaces
{
    public interface IItemExchangeService
    {
        Task<ItemVm> CreateItem(CreateItemVm model);
        Task<ItemVm[]> ListItems(SearchItemsVm query);
        Task<ExchangeResponseVm> ProposeExchange(ExchangeRequestVm model);
        Task<ExchangeResponseVm> AcceptExchange(string exchangeId);
        Task CancelExchange(string exchangeId);
    }
}
