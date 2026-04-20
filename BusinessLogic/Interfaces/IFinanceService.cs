using System.Collections.Generic;
using VaultTrack.Domains.Entities;

namespace VaultTrack.BusinessLogic.Interfaces
{
    public interface IFinanceService
    {
        decimal CalculateBalance(IEnumerable<Transaction> transactions);
        decimal GetTotalByType(IEnumerable<Transaction> transactions, string type);
    }
}
