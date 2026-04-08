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
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        private User user = new User();
        public AuthPage()
        {
            InitializeComponent();
            DataContext = user;
        }

        private void GoReg(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegPage());
        }
        private void AuthUser(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            if (string.IsNullOrEmpty(user.login))
                errors.AppendLine("Введите логин");
            if (string.IsNullOrEmpty(user.password))
                errors.AppendLine("Введите пароль");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            var existUser = DB.Context.User.FirstOrDefault(u=> u.login == user.login && u.password == user.password);
            if (existUser == null)
            {
                MessageBox.Show("Неверный логин или пароль");return;
            }
            NavigationService.Navigate(new MainPage(null,0,existUser));
            
        }
    }
}
