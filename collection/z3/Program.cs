using System;
namespace z3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var simple = new SimpleListManager<string>();
            var manager = new ListManager<string>(simple);
            manager.Add("apple");
            manager.Add("banana");
            manager.Add("cherry");
            Console.WriteLine("все элементы:");
            manager.PrintAll();
            Console.WriteLine("\nсодержится ли banana:");
            Console.WriteLine(manager.Contains("banana"));
            Console.WriteLine("\nудаляем banana");
            manager.Remove("banana");
            Console.WriteLine("\nпосле удаления:");
            manager.PrintAll();
        }
    }
}
