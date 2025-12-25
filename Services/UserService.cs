using System.Collections.Generic;
using System.Linq;
using PersonalFinanceManager.Models;

namespace PersonalFinanceManager.Services
{
    public class UserService
    {
        private List<User> users;

        public UserService(List<User> loadedUsers)
        {
            users = loadedUsers;
        }

        public List<User> GetAllUsers()
        {
            return users;
        }

        public User CreateUser(string name, string password)
        {
            var user = new User
            {
                Id = users.Count + 1,
                Name = name,
                Password = password
            };

            users.Add(user);
            return user;
        }

        public User GetUserById(int id)
        {
            return users.FirstOrDefault(u => u.Id == id);
        }
    }
}
