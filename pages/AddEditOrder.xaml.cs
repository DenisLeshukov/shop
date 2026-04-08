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
    /// Логика взаимодействия для AddEditOrder.xaml
    /// </summary>
    public partial class AddEditOrder : Page
    {
        public Order item { get; set; } = new Order();
        public Order selectedItem {  get; set; }
        public ObservableCollection<Order> Orders { get; set; } = new ObservableCollection<Order>();
        public ObservableCollection<User> users { get; set; } = new ObservableCollection<User>();
        public AddEditOrder()
        {
            InitializeComponent();
            foreach (var item in DB.Context.Order)
            {
                Orders.Add(item);
            }
            foreach(var user in DB.Context.User)
            {
                users.Add(user);
            }
            DataContext = this;
        }

        private void ListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var listView = sender as ListView;
            var selectedItem = listView?.SelectedItem as Order;
            if (selectedItem != null)
            {
                var user = DB.Context.User.FirstOrDefault(c => c.id == selectedItem.userId);

                
                var tempSource = userBox.ItemsSource;
                userBox.ItemsSource = null;
                foreach (ComboBoxItem comboItem in actionBox.Items)
                {
                    if (comboItem.Content.ToString() == selectedItem.action)
                    {
                        actionBox.SelectedItem = comboItem;
                        break;
                    }
                }
                userBox.SelectedItem = user;
                userBox.ItemsSource = tempSource;

                item = selectedItem;

                DataContext = null;
                DataContext = this;

            }
            else
            {
                MessageBox.Show("Выберите товар");
                return;
            }

        }

        private void AddOrder(object sender, RoutedEventArgs e)
        {
            string selectedAction = (actionBox.SelectedItem as ComboBoxItem)?.Content.ToString();
            if (!string.IsNullOrEmpty(selectedAction))
            {
                item.action = selectedAction;
            }
            var user = userBox.SelectedItem as User;
            if (string.IsNullOrEmpty(item.action) || userBox == null || item.endPrice == 0)
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }
            item.userId = user.id;
            if (selectedItem != null)
            {
                
                item.userId = user.id;
                DB.Context.SaveChanges();
                RefreshBasketDisplay();
            }
            else
            {
               
                item.userId = user.id;
               
                if (item.id == 0)
                {
                    DB.Context.Order.Add(item);
                   
                }
                DB.Context.SaveChanges();
                if (item.id == 0)
                {
                    MessageBox.Show("Ошибка: ID заказа не сгенерировался!");
                    return;
                }
                var history = new Histroy
                {
                    userId = user.id,
                    orderId = item.id
                };
                DB.Context.Histroy.Add(history);
                DB.Context.SaveChanges();
                RefreshBasketDisplay();
            }

        }
        private void Reset(object sender, RoutedEventArgs e)
        {
            item = new Order();
            userBox.SelectedItem = null;
            actionBox.Text = null;
            DataContext = null;
            DataContext = this;
        }

        private void RefreshBasketDisplay()
        {
            Orders.Clear();
            foreach (var order in DB.Context.Order)
            {
                Orders.Add(order);
            }
        }
        private void Back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
