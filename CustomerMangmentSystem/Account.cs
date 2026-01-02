using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerMangmentSystem
{
    internal class Account
    {

        public Customer Customer { get; }
        public List<Transaction> Transactions { get; }

        public Account(Customer customer)
        {
            Customer = customer;
            Transactions = new List<Transaction>();
        }

        public void AddTransaction(Transaction transaction)
        {
            Transactions.Add(transaction);
        }

        public decimal GetBalance()
        {
            decimal balance = 0;
            foreach (var t in Transactions)
            {
                if (t is Invoice)
                    balance += t.Amount;
                else if (t is Receipt)
                    balance -= t.Amount;
            }
            return balance;
        }

        public void PrintStatement()
        {
            Console.WriteLine($"\n=== {Customer.Name} ===");

            foreach (var t in Transactions)
            {
                Console.WriteLine($"{t.Date} | {t.Description} | {t.Amount}");
            }

            Console.WriteLine($"Total Balance: {GetBalance()}");
            Console.WriteLine("------------------------------");
        }




    }
}
