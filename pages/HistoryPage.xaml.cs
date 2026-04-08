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
    /// Логика взаимодействия для HistoryPage.xaml
    /// </summary>
    public partial class HistoryPage : Page
    {
        public User user { get; set; } = new User(); 
        public ObservableCollection<Order> Orders { get; set; } = new ObservableCollection<Order>();
        public HistoryPage(User _user)
        {
            InitializeComponent();
            if(_user !=null)
                user = _user;
            DataContext = this;
            LoadHistory();
        }
        public void LoadHistory()
        {
            Orders.Clear();

            
            var userOrders = DB.Context.Order
                .Where(o => o.userId == user.id)
                .ToList();

            foreach (var order in userOrders)
            {
                Orders.Add(order);
            }

            DataContext = null;
            DataContext = this;


        }

        private void Back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
