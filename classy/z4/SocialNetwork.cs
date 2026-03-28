using System;

namespace z4
{
    internal class SocialNetwork
    {
        public User[] Users;

        public SocialNetwork(User[] users)
        {
            Users = users;
        }
        public User[] GetMostPopularUsers(int minFollowers)
        {
            int count = 0;
            for (int i = 0; i < Users.Length; i++)
            {
                if (Users[i].FollowersCount > minFollowers)
                    count++;
            }
            User[] result = new User[count];
            int index = 0;
            for (int i = 0; i < Users.Length; i++)
            {
                if (Users[i].FollowersCount > minFollowers)
                {
                    result[index] = Users[i];
                    index++;
                }
            }
            return result;
        }
        public User[] GetInactiveUsers(int days)
        {
            DateTime limit = DateTime.Now.AddDays(-days);
            int count = 0;
            for (int i = 0; i < Users.Length; i++)
            {
                if (Users[i].LastActiveDate < limit)
                    count++;
            }
            User[] result = new User[count];
            int index = 0;
            for (int i = 0; i < Users.Length; i++)
            {
                if (Users[i].LastActiveDate < limit)
                {
                    result[index] = Users[i];
                    index++;
                }
            }
            return result;
        }
    }
}
