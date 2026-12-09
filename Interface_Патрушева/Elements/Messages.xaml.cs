using Interface_Патрушева.Classes;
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

namespace Interface_Патрушева.Elements
{
    /// <summary>
    /// Логика взаимодействия для Messages.xaml
    /// </summary>
    public partial class Messages : UserControl
    {
        public MessagesContext ThisMessage;
        public Messages(MessagesContext messages)
        {
            InitializeComponent();

            // запоминаем сообщение с которым взаимодействуем
            ThisMessage = messages;

            //отображение текста соо
            Message.Text = messages.Message;

            //отображение даты соо
            Data.Text = messages.Create.ToString("dd.MM.yyyy");

            // картинка, если есть
            if (!string.IsNullOrEmpty(messages.ImgPath))
            {
                MessageImage.Source = new BitmapImage(new Uri(messages.ImgPath));
            }
            else
            {
                MessageImage.Visibility = Visibility.Collapsed;
            }
        }

        // метод удаления соо
        private void DeleteMessage(object sender, MouseButtonEventArgs e)
        {
            ThisMessage.Delete();
            MainWindow.mainWindow.parentMessage.Children.Remove(this);
        }

        // метод изменения соо
        private void change_message(object sender, MouseButtonEventArgs e)
        {
            // текст соо обратно в текст бокс
            MainWindow.mainWindow.Message.Text = ThisMessage.Message;

            ThisMessage.Delete();
            MainWindow.mainWindow.parentMessage.Children.Remove(this);
        }
    }
}
