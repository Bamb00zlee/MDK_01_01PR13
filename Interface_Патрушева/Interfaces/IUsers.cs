using Interface_Патрушева.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_Патрушева.Interfaces
{
    public interface IUsers
    {
        // метод получения всех пользователей
        void All(out List<Users> Users);
    }
}
