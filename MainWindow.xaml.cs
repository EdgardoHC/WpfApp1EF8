using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp1EF8.Models;

namespace WpfApp1EF8
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly NorthwindContext _context = new NorthwindContext();

        public MainWindow()
        {
            InitializeComponent(); 
            LoadData();
        }
        private void LoadData()
        {
            var products = _context.Products
                                   .OrderBy(p => p.ProductName)
                                   .ToList();
            ProductsDataGrid.ItemsSource = products;
        }
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new ProductWindow();
            if (window.ShowDialog() == true)
            {
                _context.Products.Add(window.Product);
                _context.SaveChanges();
                LoadData();
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem is Product selected)
            {
                var window = new ProductWindow(selected);
                if (window.ShowDialog() == true)
                {
                    _context.SaveChanges();
                    LoadData();
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem is Product selected)
            {
                if (MessageBox.Show("¿Eliminar producto?", "Confirmar", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    _context.Products.Remove(selected);
                    _context.SaveChanges();
                    LoadData();
                }
            }
        }

    }
}