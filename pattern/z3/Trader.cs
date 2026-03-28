namespace z3
{
    public class Trader : ICurrencyObserver
    {
        private string _name;

        public Trader(string name)
        {
            _name = name;
        }

        public void Update(string currency, double rate)
        {
            Console.WriteLine($"trader {_name} notified: {currency} = {rate}");
        }
    }
}
