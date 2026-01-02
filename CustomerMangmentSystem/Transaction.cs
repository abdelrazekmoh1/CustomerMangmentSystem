using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerMangmentSystem
{
    public abstract class Transaction
    {
        public string TransactionId { get; }
        public DateTime Date { get; }
        public decimal Amount { get; }
        public string Description { get; }

        protected Transaction(string id, decimal amount, string description)
        {
            TransactionId = id;
            Date = DateTime.Now;
            Amount = amount;
            Description = description;
        }

        public abstract decimal GetBalance();
    }



}
