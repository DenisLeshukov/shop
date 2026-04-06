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
        public decimal EndPrice { get; set; } = 0;
        public ObservableCollection<Catalog> Basket { get; set; } = new ObservableCollection<Catalog>();
        public BasketPage(ObservableCollection<Catalog> _basket, decimal _endPrice)
        {
            InitializeComponent();
            Basket = _basket;
            EndPrice = _endPrice;
            DataContext = this;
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
            Catalog product = new Catalog();
            foreach(var item in Basket)
            {
                var newItem = new Order
                {
                    
                    catalogId = item.id,
                    action = "Оформлен",
                    endPrice = EndPrice
                };
                if(newItem.id == 0)
                {
                    DB.Context.Order.Add(newItem);

                }

                DB.Context.SaveChanges();
                

            }
           
        }
    }
}
