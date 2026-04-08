using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Логика взаимодействия для AddEditUser.xaml
    /// </summary>
    public partial class AddEditUser : Page
    {
        public ObservableCollection<User> Users { get; set; }  = new ObservableCollection<User>();

        public User selectedItem { get; set; }
        public User user { get; set; } = new User();
        public ObservableCollection<Role> roles { get; set; } = new ObservableCollection<Role>();
        public AddEditUser()
        {
            InitializeComponent();
            foreach( var role in DB.Context.Role)
            {
                roles.Add(role);
            }
            foreach(var user in DB.Context.User)
            {
                Users.Add(user);
            }
            DataContext = this;
        }

        private void ListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var listView = sender as ListView;
            var selectedUser = listView?.SelectedItem as User;

            if (selectedUser != null)
            {
                selectedItem = selectedUser;

                user.id = selectedUser.id;
                user.fio = selectedUser.fio;
                user.login = selectedUser.login;
                user.password = selectedUser.password;
                user.roleid = selectedUser.roleid; // Этого достаточно!

                DataContext = null;
                DataContext = this;
            }
        }

        private void AddUser(object sender, RoutedEventArgs e)
        {
            var selectedRole = roleBox.SelectedItem as Role;

            if (string.IsNullOrEmpty(user.fio) ||
                string.IsNullOrEmpty(user.login) ||
                string.IsNullOrEmpty(user.password) ||
                selectedRole == null)
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

           
            var existingUser = DB.Context.User.FirstOrDefault(u => u.login == user.login);

            if (existingUser != null && selectedItem != null && existingUser.id != selectedItem.id)
            {
                MessageBox.Show("Пользователь с таким логином уже существует!");
                return;
            }

            if (selectedItem != null) 
            {
                var userToUpdate = DB.Context.User.Find(selectedItem.id);
                if (userToUpdate != null)
                {
                    userToUpdate.fio = user.fio;
                    userToUpdate.login = user.login;
                    userToUpdate.password = user.password; 
                    userToUpdate.roleid = selectedRole.id;

                    DB.Context.SaveChanges();
                    MessageBox.Show("Пользователь обновлен");
                }
            }
            else 
            {
                var newUser = new User
                {
                    
                    fio = user.fio,
                    login = user.login,
                    password = user.password,
                    roleid = selectedRole.id
                };

                DB.Context.User.Add(newUser);
                DB.Context.SaveChanges();
                MessageBox.Show("Пользователь добавлен");
            }

            RefreshBasketDisplay();

            
        }

        

        private void RefreshBasketDisplay()
        {
            Users.Clear();
            foreach (var user in DB.Context.User)
            {
                Users.Add(user);
            }
        }
        private void Reset(object sender, RoutedEventArgs e)
        {

        }

        private void Back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
