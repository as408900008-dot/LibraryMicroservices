using System;
using System.Collections.Generic;
using System.Linq;
using LibraryMicroservices_docker.Models;

namespace LibraryMicroservices_docker.Services
{
    public class UserProfileService
    {
        private List<User> _users = new();

        public User RegisterUser(string name)
        {
            var user = new User
            {
                Name = name
            };

            _users.Add(user);
            Console.WriteLine($"Пользователь зарегистрирован: {name}");
            return user;
        }

        public User GetUser(string id)
        {
            return _users.FirstOrDefault(u => u.Id == id);
        }

        public List<User> GetAllUsers()
        {
            return _users;
        }

        public bool UserExists(string userId)
        {
            return _users.Any(u => u.Id == userId);
        }
    }
}