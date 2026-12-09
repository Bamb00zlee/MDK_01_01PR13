using Interface_Патрушева.Classes;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Interface_Патрушева
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // пользователи
        public UsersContext usersContext = new UsersContext();
        public MessagesContext messagesContext = new MessagesContext();
        public int IdSelectUser = -1;
        public static MainWindow mainWindow;
        public MainWindow()
        {
            InitializeComponent();
            mainWindow = this;
            LoadUsers();
        }

        public void LoadUsers()
        {
            foreach(Models.Users User in usersContext.AllUsers)
            {
                ParentUser.Children.Add(new Elements.Users(User));
            }
        }

        public void SelectUser(Models.Users user)
        {
            if (user != null)
                // ищем индекс пользователя
                IdSelectUser = usersContext.AllUsers.FindIndex(x => x == user);
            parentMessage.Children.Clear();

            // перебор соо от пользователя
            foreach (MessagesContext Messages in MessagesContext.AllMessages.FindAll(x=>x.IdUser == IdSelectUser))
                parentMessage.Children.Add(new Elements.Messages(Messages));
            
            // включаем блок отправки соо
            BlockMessage.IsEnabled = true;
        }

        private void SendMessages(object sender, KeyEventArgs e)
        {
            if(e.Key == System.Windows.Input.Key.Enter)
            {
                if (IdSelectUser == -1) return; // не выбран пользователь
                MessagesContext newMessages = new MessagesContext(Message.Text, DateTime.Now, IdSelectUser);
                newMessages.Save();
                Message.Text = "";
                SelectUser(null);
            }
        }


        private void SendImage(object sender, MouseButtonEventArgs e)
        {
            if (IdSelectUser == -1) return; // не выбран пользователь

            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp";
            if (ofd.ShowDialog() == true)
            {
                MessagesContext newMessages = new MessagesContext(Message.Text, DateTime.Now, IdSelectUser, ofd.FileName);
                newMessages.Save();
                Message.Text = "";
                SelectUser(null);
            }
        }
    }
}
