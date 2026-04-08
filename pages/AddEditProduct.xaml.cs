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
    /// Логика взаимодействия для AddEditProduct.xaml
    /// </summary>
    public partial class AddEditProduct : Page
    {
        public Catalog selectedItem { get; set; }
        public ObservableCollection<Category> categories { get; set; } = new ObservableCollection<Category>();
        public ObservableCollection<Catalog> Products { get; set; } = new ObservableCollection<Catalog>();
        public Catalog item { get; set; } = new Catalog();
        
        public AddEditProduct()
        {
            InitializeComponent();
            foreach(var item in DB.Context.Category)
            {
                categories.Add(item);
            }
            foreach (var product in DB.Context.Catalog)
            {
                Products.Add(product);
            }
            DataContext = this;

        }

        private void AddProduct(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(item.product) || categoryBox == null || item.price == 0 || item.count == 0)
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }
            if(selectedItem != null)
            {
                var category = DB.Context.Category.FirstOrDefault(c => c.name == categoryBox.Text);
                item.categoryId = category.id;
                DB.Context.SaveChanges();
                RefreshBasketDisplay();
            }
            else
            {
                var category = DB.Context.Category.FirstOrDefault(c => c.name == categoryBox.Text);
                item.categoryId = category.id;

                if (item.id == 0)
                {
                    DB.Context.Catalog.Add(item);
                }
                DB.Context.SaveChanges();
                RefreshBasketDisplay();
            }
                
        }
        private void Reset(object sender, RoutedEventArgs e)
        {
            item = new Catalog();
            categoryBox.SelectedItem = null;
            DataContext = null;
            DataContext = this;
        }

        private void RefreshBasketDisplay()
        {
            Products.Clear();
            foreach (var product in DB.Context.Catalog)
            {
                Products.Add(product);
            }
        }

        private void ListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var listView = sender as ListView;
            var selectedItem = listView?.SelectedItem as Catalog;
            if (selectedItem != null)
            {
                var category = DB.Context.Category.FirstOrDefault(c => c.id == selectedItem.categoryId);

               
                var tempSource = categoryBox.ItemsSource;
                categoryBox.ItemsSource = null;

                categoryBox.SelectedItem = category;  
                categoryBox.ItemsSource = tempSource;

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
        private void Back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
