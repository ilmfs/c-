namespace two
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = 1234;
            int a = n / 1000;     
            int b = (n / 100) % 10; 
            int c = (n / 10) % 10; 
            int d = n % 10;        
            int result = b * 1000 + a * 100 + c * 10 + d;
            Console.WriteLine(result);
        }
    }
}
