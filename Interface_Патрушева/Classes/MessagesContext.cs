using Interface_Патрушева.Interfaces;
using Interface_Патрушева.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_Патрушева.Classes
{
    public class MessagesContext : Messages, IMessages
    {
        public static List<Messages> AllMessages;
        public MessagesContext() => All(out AllMessages);

        public MessagesContext(string Message, DateTime Create, int IdUser) : base(Message, Create, IdUser)
        {

        }

        public void All(out List<Messages> Messages) =>
            Messages = new List<Messages>();

        // удаление сообщений
        public void Delete() =>
            AllMessages.Remove(this);

        // метод добавления
        public void Save(bool Update = false)
        {
            if (Update == false)
                AllMessages.Add(this);
        }

        // метод изменения
        public void ChangMessage(Messages messages)
        {
            
        }
    }
}
