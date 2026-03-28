namespace z3
{
    public class  Bank: ICurrencyObserver
    {
        private string _name;

        public Bank(string name)
        {
            _name = name;
        }

        public void Update(string currency, double rate)
        {
            Console.WriteLine($"bank {_name} updated its systems: {currency} = {rate}");
        }
    }
}
