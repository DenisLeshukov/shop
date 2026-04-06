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

namespace ShopLeshukov.pages
{
    /// <summary>
    /// Логика взаимодействия для RegPage.xaml
    /// </summary>
    public partial class RegPage : Page
    {
        private User user = new User();
        public RegPage()
        {
            InitializeComponent();
            DataContext = user;
        }

        private void RegUser(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            if (string.IsNullOrEmpty(user.fio))
                errors.AppendLine("Введите ФИО");
            if (string.IsNullOrEmpty(user.login))
                errors.AppendLine("Введите логин");
            if (string.IsNullOrEmpty(user.password))
                errors.AppendLine("Введите пароль");

            if(errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            if(user.id == 0)
            {
                user.roleid = 6;
                DB.Context.User.Add(user);
            }
            try
            {
                DB.Context.SaveChanges();
                MessageBox.Show("Информация сохранена", "Сообщение", MessageBoxButton.OK,MessageBoxImage.Information);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Сообщение", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            
        }

        private void GoAuth(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthPage());
        }
    }
}
