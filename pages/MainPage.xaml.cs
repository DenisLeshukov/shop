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
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public decimal endPrice { get; set; } = 0;
        public User user = new User();
        public ObservableCollection<Catalog> Products { get; set; } = new ObservableCollection<Catalog>();
        public ObservableCollection<Catalog> Basket { get; set; } = new ObservableCollection<Catalog>();
        public Catalog product = new Catalog();

        
        public MainPage(ObservableCollection<Catalog> _basket, decimal _endPrice,User _user)
        {
            InitializeComponent();
            foreach(var product in DB.Context.Catalog)
            {
                Products.Add(product);
            }
            if(_basket != null)
            {
                Basket = _basket;
            }
            if(user != null)
            {
                user = _user;
            }
          
            endPrice = _endPrice;
            DataContext = this;
        }

        private void AddBasket(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var prod = btn.DataContext as Catalog;

            var existItem = Basket.FirstOrDefault(x=>x.id==prod.id);
            if(existItem != null)
            {
                var dbproduct = DB.Context.Catalog.FirstOrDefault(x => x.id == existItem.id);
                if (dbproduct.count > existItem.count)
                {
                    existItem.count++;

                }
                else
                {
                    MessageBox.Show("Недостаточно товаров");
                }
            }
            else
            {
                var newItem = new Catalog
                {
                    id = prod.id,
                    product = prod.product,
                    categoryId = prod.categoryId,
                    price = prod.price,
                    count = 1
                };
                Basket.Add(newItem);
            }
            endPrice = Basket.Sum(item => item.price * item.count);
            
        }
        

        private void GoBasket(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new BasketPage(Basket,endPrice, user));
            
           
        }

        private void EditProduct(object sender, RoutedEventArgs e)
        {
            if (user.roleid == 5 || user.roleid == 4)
            {
                NavigationService.Navigate(new AddEditProduct());
                


            }
            else
            {
                MessageBox.Show("Вы не обладаете определнными правами");
                return;
            }
               
        }
        private void EditOrder(object sender, RoutedEventArgs e)
        {

            if (user.roleid == 5)
            {
                NavigationService.Navigate(new AddEditOrder());
                


            }
            else
            {
                MessageBox.Show("Вы не обладаете определнными правами");
                return;
            }
           


        }
        private void EditUser(object sender, RoutedEventArgs e)
        {

            if (user.roleid == 5)
            {
                NavigationService.Navigate(new AddEditUser());
               


            }
            else
            {
                MessageBox.Show("Вы не обладаете определнными правами");
                return;
            }
                


        }
        private void EditCategory(object sender, RoutedEventArgs e)
        {
            if (user.roleid == 5 || user.roleid == 4)
            {
                NavigationService.Navigate(new AddEditCategory());

            }
            else
            {
                MessageBox.Show("Вы не обладаете определнными правами");
                return;
            }
           

        }
        private void History(object sender, RoutedEventArgs e)
        {
           

            NavigationService.Navigate(new HistoryPage(user));

        }
    }
}
