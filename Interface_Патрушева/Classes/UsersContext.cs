using Interface_Патрушева.Interfaces;
using Interface_Патрушева.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_Патрушева.Classes
{
    public class UsersContext : Users, IUsers
    {
        public List<Users> AllUsers;
        public UsersContext() =>
            this.All(out AllUsers);

        public void All(out List<Users> Users)
        {
            // инициализация списков
            Users = new List<Users>();

            AllUsers.Add(new Users(1, "Аликина Ольга"));
            AllUsers.Add(new Users(2, "Бояркин Даниил"));
            AllUsers.Add(new Users(3, "Неизвестная Дарья"));
            AllUsers.Add(new Users(4, "Шардина Евгения"));
            AllUsers.Add(new Users(5, "Стайкова Софья"));
            AllUsers.Add(new Users(6, "Патрушева Наталья"));
            AllUsers.Add(new Users(7, "Кандакова Ангелина"));
            AllUsers.Add(new Users(8, "Лозовицкая Ирина"));
            AllUsers.Add(new Users(9, "Волегов Егор"));
            AllUsers.Add(new Users(10, "Минобаев Олег"));
            AllUsers.Add(new Users(11, "Похличенко Егорий"));
            AllUsers.Add(new Users(12, "Малыгина Марина"));
            AllUsers.Add(new Users(13, "Евдокимова Валерия"));
            AllUsers.Add(new Users(14, "Евдокимова Евгения"));
            AllUsers.Add(new Users(15, "Кандакова Ангелина"));
            AllUsers.Add(new Users(16, "Соснина Диана"));
            AllUsers.Add(new Users(17, "Патрушева Анастасия"));
            AllUsers.Add(new Users(18, "Юлдашева Мария"));
            AllUsers.Add(new Users(19, "Павлов Алексей"));
            AllUsers.Add(new Users(20, "Грюнов Павел"));
        }
    }
}
