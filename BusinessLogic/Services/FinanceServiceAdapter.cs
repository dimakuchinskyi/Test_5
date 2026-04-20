using System.Collections.Generic;
using VaultTrack.BusinessLogic.Interfaces;
using VaultTrack.Domains.Entities;

namespace VaultTrack.BusinessLogic.Services
{
    public class FinanceServiceAdapter : IFinanceService
    {
        private readonly FinanceService _inner = new FinanceService();

        public decimal CalculateBalance(IEnumerable<Transaction> transactions) => _inner.CalculateBalance(transactions);

        public decimal GetTotalByType(IEnumerable<Transaction> transactions, string type) => _inner.GetTotalByType(transactions, type);
    }
}
