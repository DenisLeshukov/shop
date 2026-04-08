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
    /// Логика взаимодействия для BasketPage.xaml
    /// </summary>
    public partial class BasketPage : Page
    {
        public User user = new User();
        public decimal EndPrice { get; set; } = 0;
        public ObservableCollection<Catalog> Basket { get; set; } = new ObservableCollection<Catalog>();
        public BasketPage(ObservableCollection<Catalog> _basket, decimal _endPrice, User _user)
        {
            InitializeComponent();
            Basket = _basket;
            EndPrice = _endPrice;
            DataContext = this;
            if (user != null)
            {
                user=_user;
            }
        }
        private void AddBasket(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var prod = btn.DataContext as Catalog;

            var existItem = Basket.FirstOrDefault(x => x.id == prod.id);
            if (existItem != null)
            {
                var dbproduct = DB.Context.Catalog.FirstOrDefault(x => x.id == existItem.id);
                if(dbproduct.count > existItem.count)
                {
                    existItem.count++;
                    
                    RefreshBasketDisplay();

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

        }
        private void RemoveBasket(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var prod = btn.DataContext as Catalog;

            var existItem = Basket.FirstOrDefault(x => x.id == prod.id);
            var dbproduct = DB.Context.Catalog.FirstOrDefault(x => x.id == existItem.id);
            if (existItem != null)
            {
                if(existItem.count <= 1)
                {
                    Basket.Remove(existItem);
                }
                else
                {
                    existItem.count--;
                }
                    
                RefreshBasketDisplay();
            }
            else
            {
               
                Basket.Remove(existItem);
                
            }

        }
        private void RefreshBasketDisplay()
        {
           
            var temp = new ObservableCollection<Catalog>(Basket);
            Basket.Clear();
            foreach (var item in temp)
            {
                Basket.Add(item);
                EndPrice += item.price;
            }
            EndPrice = Basket.Sum(item => item.price * item.count);
            DataContext = null;
            DataContext = this;
            temp.Clear();
        }

        private void goBack(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MainPage(Basket,EndPrice,null));
        }

        private void AddOrder(object sender, RoutedEventArgs e)
        {
            if (user != null)
            {
                var existingUser = DB.Context.User.FirstOrDefault(u => u.id == user.id);
            }


            var order = new Order
            {
                action="Оформлен",
                endPrice=EndPrice,
                userId=user.id,
            };
            if(order.id == 0)
            {

                DB.Context.Order.Add(order);
               
            }
            DB.Context.SaveChanges();
            var history = new Histroy
            {
                userId = user.id,
                orderId = order.id
            };
            DB.Context.Histroy.Add(history);
            DB.Context.SaveChanges();
            foreach (var item in Basket)
            {
                var orderItem = new orderItem
                {
                    orderId=order.id,
                    catalogId=item.id,
                    count =item.count,
                    price=item.price,
                };
                if(orderItem.id == 0)
                {
                    DB.Context.orderItem.Add(orderItem);
                }
              
            }
            DB.Context.SaveChanges();
           
        }
    }
}
