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
    /// Логика взаимодействия для AddEditCategory.xaml
    /// </summary>
    public partial class AddEditCategory : Page
    {
        public Category selectedItem { get; set; }
        public Category item { get; set; } = new Category();
        public ObservableCollection<Category> categories { get; set; } = new ObservableCollection<Category>();
        public AddEditCategory()
        {
            InitializeComponent();
            foreach(var item in DB.Context.Category)
            {
                categories.Add(item);
            }
            DataContext = this;
        }

        private void ListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var listView = sender as ListView;
            var selectedCategory = listView?.SelectedItem as Category;

            if (selectedCategory != null)
            {
               
                selectedItem = selectedCategory;

            
                item.id = selectedCategory.id;
                item.name = selectedCategory.name;

               
                DataContext = null;
                DataContext = this;

              
              
            }
            else
            {
                MessageBox.Show("Выберите категорию для редактирования");
            }
        }
        private void AddCategory(object sender, RoutedEventArgs e)
        {
           
            
            if (string.IsNullOrEmpty(item.name))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }
            var existingCategory = DB.Context.Category.FirstOrDefault(c => c.name == item.name);
            if (existingCategory != null)
            {
                MessageBox.Show("Категория с таким названием уже существует!");
                return;
            }
            if (selectedItem != null)
            {
                var categoryToUpdate = DB.Context.Category.Find(selectedItem.id);
                if (categoryToUpdate != null)
                {
                    categoryToUpdate.name = item.name;
                    DB.Context.SaveChanges();
                    MessageBox.Show("Категория обновлена");
                }
            }
            else
            {

                var newCategory = new Category
                {
                    name = item.name
                };

                DB.Context.Category.Add(newCategory);
                DB.Context.SaveChanges();
                MessageBox.Show("Категория добавлена");
            }
            RefreshBasketDisplay();

        }
        private void Reset(object sender, RoutedEventArgs e)
        {
            item = new Category();
            selectedItem = null;
            DataContext = null;
            DataContext = this;
        }

        private void RefreshBasketDisplay()
        {
            categories.Clear();
            foreach (var category in DB.Context.Category)
            {
                categories.Add(category);
            }
        }
        private void Back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
