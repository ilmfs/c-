namespace one
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double rasstoyaniedodachi = 67;
            double rashodbenzinana100km = 8.5;
            double cenalitrabenzinarib = 6.5;
            double polniyput = rasstoyaniedodachi * 2;
            double rashodtopliva = polniyput * (rashodbenzinana100km / 100);
            double poezdkanadachy = rashodtopliva * cenalitrabenzinarib;
            Console.WriteLine(poezdkanadachy);
        }
    }
}
