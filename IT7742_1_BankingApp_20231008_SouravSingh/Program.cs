using System;

namespace SouravBankingApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("== Sourav Banking App ==");

            Customer c1 = new Customer(1, "Sourav", "sourav@gmail.com", true);

            EverydayAccount e = new EverydayAccount(101, 500m);
            InvestmentAccount i = new InvestmentAccount(202, 800m, 5m, 10m);
            OmniAccount o = new OmniAccount(303, 1200m, 4m, 200m, 15m);

            c1.AddAccount(e);
            c1.AddAccount(i);
            c1.AddAccount(o);

            e.Deposit(200m);
            Console.WriteLine(e.LastNote());
            Console.WriteLine(e.Withdraw(100m, c1.IsStaff()));
            Console.WriteLine(e.AddInterest());

            Console.WriteLine(i.Withdraw(2000m, c1.IsStaff()));
            Console.WriteLine(i.AddInterest());
            Console.WriteLine(i.Info());

            Console.WriteLine(o.Withdraw(1500m, c1.IsStaff()));
            Console.WriteLine(o.AddInterest());
            Console.WriteLine(o.Info());

            Console.WriteLine("== Done ==");
        }
    }
}

