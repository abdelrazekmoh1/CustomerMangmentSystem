using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerMangmentSystem
{
    internal class SystemManager
    {

        private int _idGenerator = 1;
        public List<Account> Accounts { get; } = new();

        public Account CreateAccount(Customer customer)
        {
            var account = new Account(customer);
            Accounts.Add(account);
            return account;
        }

        public Invoice CreateInvoice(decimal amount, string desc)
        {
            Invoice invoice = new Invoice($"{_idGenerator}", amount, desc);
            return invoice;
        }

        public Receipt CreateReceipt(decimal amount, string desc)
        {
            Receipt receipt = new Receipt($"{ _idGenerator++ }", amount, desc);
            return receipt;
        }


    }
}
