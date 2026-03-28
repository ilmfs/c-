using System;

namespace z4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            User[] users =
            {
                new User("jennie", 12000000, 50, DateTime.Now.AddDays(-1)),
                new User("ladygaga", 56000000, 300, DateTime.Now.AddDays(-40)),
                new User("arianagrande", 90000000, 500, DateTime.Now.AddDays(-5)),
                new User("lanadelrey", 15000000, 120, DateTime.Now.AddDays(-100))
            };
            SocialNetwork sn = new SocialNetwork(users);
            Console.WriteLine("Популярные пользователи (>20 млн подписчиков):");
            User[] popular = sn.GetMostPopularUsers(20000000);
            for (int i = 0; i < popular.Length; i++)
            {
                popular[i].PrintInfo();
            }
            Console.WriteLine("\nНеактивные пользователи (не заходили 30 дней):");
            User[] inactive = sn.GetInactiveUsers(30);
            for (int i = 0; i < inactive.Length; i++)
            {
                inactive[i].PrintInfo();
            }
        }
    }
}
