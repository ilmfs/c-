using System;

namespace z4
{
    public partial class User
    {
        public string Username;
        public int FollowersCount;
        public int PostsCount;
        public DateTime LastActiveDate;

        public User(string username, int followers, int posts, DateTime lastActive)
        {
            Username = username;
            FollowersCount = followers;
            PostsCount = posts;
            LastActiveDate = lastActive;
        }
    }
}
