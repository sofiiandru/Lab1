using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1
{
    internal class User
    {
        private int IdUser;
        public string Name;
        public string Surname;
        public string Email;
        public string Password;
        public UserRole Role;

        public User(int idUser, string name, string surname, string email, string password)
        {
            IdUser = idUser;
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Surname = surname ?? throw new ArgumentNullException(nameof(surname));
            Email = email ?? throw new ArgumentNullException(nameof(email));
            Password = password ?? throw new ArgumentNullException(nameof(password));
        }

    }
    public enum UserRole
    { 
        Admin,
        User,
        Moderator,
        Organizer
    }
}
