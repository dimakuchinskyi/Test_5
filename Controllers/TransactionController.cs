using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using VaultTrack.BusinessLogic.Interfaces;
using VaultTrack.Domains.Entities;

namespace VaultTrack.Controllers
{
    public class TransactionController
    {
        private readonly ITransactionService _service;

        public TransactionController(ITransactionService service)
        {
            _service = service;
        }

        public Task<List<Transaction>> GetAllTransactions(string userId) => _service.GetAllTransactions(userId);

        public decimal GetCurrentBalance(IEnumerable<Transaction> transactions) => _service.GetCurrentBalance(transactions);

        public Task Delete(int id) => _service.DeleteTransaction(id);
    }
}