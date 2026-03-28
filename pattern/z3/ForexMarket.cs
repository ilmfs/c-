namespace z3
{
    public class ForexMarket
    {
        private List<ICurrencyObserver> _observers = new List<ICurrencyObserver>();

        public void AddObserver(ICurrencyObserver observer)
        {
            _observers.Add(observer);
        }

        public void RemoveObserver(ICurrencyObserver observer)
        {
            _observers.Remove(observer);
        }

        public void SetRate(string currency, double rate)
        {
            Console.WriteLine($"market update: {currency} = {rate}");

            foreach (var observer in _observers)
            {
                observer.Update(currency, rate);
            }
        }
    }
}
