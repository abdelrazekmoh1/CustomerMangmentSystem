namespace CustomerMangmentSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SystemManager mySystem = new SystemManager();

            var customer1 = new Customer("100", "AbdelRazek mohamed", "01155181632");
            var customer2 = new Customer("200", "Islam AbdelKareem", "01166998541");
            //Console.WriteLine(customer1.ToString());
            //Console.WriteLine(customer2.ToString());

            Account account1 = mySystem.CreateAccount(customer1);
            Account account2 = mySystem.CreateAccount(customer2);


            // account1
            Transaction invoice1 = mySystem.CreateInvoice(7500, "PC");
            account1.AddTransaction(invoice1);

            Transaction invoice2 = mySystem.CreateInvoice(1500, "LCD Screen");
            account1.AddTransaction(invoice2);

            Transaction receipt1 = mySystem.CreateReceipt(4000, "payment cash");
            account1.AddTransaction(receipt1);


            // account2
            Transaction invoice3 = mySystem.CreateInvoice(15000, "Lap Top");
            account2.AddTransaction(invoice3);

            Transaction invoice4 = mySystem.CreateInvoice(1000, "Bag + Charger ");
            account2.AddTransaction(invoice4);

            Transaction receipt2 = mySystem.CreateReceipt(10000, "payment cash");
            account2.AddTransaction(receipt2);


            account1.PrintStatement();
            account2.PrintStatement();
        }
    }
}
