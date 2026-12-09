using Interface_Патрушева.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_Патрушева.Interfaces
{
    public interface IMessages
    {
        // метод получения всех сообщений
        void All(out List<Messages> Messages);

        // метод сохранения сообщения
        void Save(bool Update = false);
        
        // метод удалени сообщения
        void Delete();

        // метод изменения
        void ChangMessage(Messages messages);
    }
}
