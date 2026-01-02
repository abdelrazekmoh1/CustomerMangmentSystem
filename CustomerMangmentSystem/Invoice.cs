using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerMangmentSystem
{
    public class Invoice:Transaction
    {
        public Invoice(string id, decimal amount, string description)
       : base(id, amount, description) { }

        public override decimal GetBalance()
        {
            return Amount; 
        }
    }
}
