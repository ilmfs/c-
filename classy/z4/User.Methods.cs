using System;

namespace z4
{
    public partial class User
    {
        public void PrintInfo()
        {
            Console.WriteLine($"{Username} — подписчики: {FollowersCount}, постов: {PostsCount}, активность: {LastActiveDate.ToShortDateString()}");
        }
    }
}
