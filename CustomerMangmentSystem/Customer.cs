using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerMangmentSystem
{
    internal class Customer
    {

        public string CustomerId { get; }
        public string Name { get; }
        public string Phone { get; }

        public Customer(string id, string name, string phone)
        {
            CustomerId = id;
            Name = name;
            Phone = phone;
        }

        public override string ToString()
        {
            return $"{Name} - {Phone}";
        }


    }
}
