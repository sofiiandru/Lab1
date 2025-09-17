using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1
{
    internal class Admin : User
    {
        public Admin(int idUser, string name, string surname, string email, string password) : base(idUser, name, surname, email, password)
        { 
            Role = UserRole.Admin; 
        }
        
    }
}
