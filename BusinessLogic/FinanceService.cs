using System.Collections.Generic;
using System.Linq;
using VaultTrack.Domains.Entities;

namespace VaultTrack.BusinessLogic
{
    public class FinanceService
    {
        public decimal CalculateBalance(IEnumerable<Transaction> transactions)
        {
            var income = transactions.Where(t => t.Type == "Income").Sum(t => t.Amount);
            var expense = transactions.Where(t => t.Type == "Expense").Sum(t => t.Amount);
            return income - expense;
        }

        public decimal GetTotalByType(IEnumerable<Transaction> transactions, string type)
        {
            return transactions.Where(t => t.Type == type).Sum(t => t.Amount);
        }
    }
}