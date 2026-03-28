using System;
namespace z4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("watcher started");
            var watcher = new FileWatcher("watched");
            Console.WriteLine("изменяй файлы в папке 'watched'");
            Console.ReadLine();
        }
    }
}
