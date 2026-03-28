namespace z2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var director = new HTMLDirector();
            IHTMLBuilder builder = new BootstrapHTMLBuilder();
            var page = director.BuildSimplePage(builder, "My Page", "Hello, world!");
            Console.WriteLine(page.GetResult());
        }
    }
}
