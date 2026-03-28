using System;

namespace z2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MultiMapManager<string, string> manager = new MultiMapManager<string, string>();
            manager.Add("user1", "email1");
            manager.Add("user1", "email2");
            manager.Add("user2", "email3");
            Console.WriteLine("вся коллекция:");
            manager.Print();
            Console.WriteLine("\nпоиск по ключу user1:");
            foreach (var v in manager.Search("user1"))
                Console.WriteLine(v);
            Console.WriteLine("\nудаляем email2 у user1");
            manager.Remove("user1", "email2");
            Console.WriteLine("\nпосле удаления:");
            manager.Print();
        }
    }
}
