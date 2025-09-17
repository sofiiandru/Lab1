using Lab1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1.Service
{
    internal class AuthService
    {
        private readonly List<User> _users;
        public AuthService()
        {
            _users = new List<User>
            {
                new Admin(1, "Admin", "Admin", "admin@gmail.com", "12345678"),
                new Organizer(2, "Organizer", "Organizer", "organizer@gmail.com", "12345678"),
                new Moderator(3, "Moderator", "Moderator", "moderator@gmail.com", "12345678"),
                new User(4, "User", "User", "user@gmail.com", "12345678")

            };

        }
        public User? Authentificate(string login, string password)
        { return _users.FirstOrDefault(u=> u.Email  == login && u.Password == password); }}

    
}
