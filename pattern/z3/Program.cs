using System.Diagnostics;

namespace z3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var market = new ForexMarket();

            var trader = new Trader("alex");
            var bank = new Bank("belbank");

            market.AddObserver(trader);
            market.AddObserver(bank);

            market.SetRate("USD", 3.25);
            market.SetRate("EUR", 3.45);
        }
    }
}
