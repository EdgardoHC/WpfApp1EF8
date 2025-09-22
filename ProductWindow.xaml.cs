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
using System.Windows.Shapes;
using WpfApp1EF8.Models;

namespace WpfApp1EF8
{
    /// <summary>
    /// Lógica de interacción para ProductWindow.xaml
    /// </summary>
    public partial class ProductWindow : Window
    {
        public Product Product { get; private set; }
        private bool isEdit;

        public ProductWindow(Product product = null)
        {
            InitializeComponent();

            if (product != null)
            {
                Product = product;
                isEdit = true;

                NameTextBox.Text = product.ProductName;
                PriceTextBox.Text = product.UnitPrice.ToString();
                StockTextBox.Text = product.UnitsInStock.ToString();

            }
            else
            {
                Product = new Product();
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            Product.ProductName = NameTextBox.Text;
            if (decimal.TryParse(PriceTextBox.Text, out var price))
                Product.UnitPrice = price;
            if (short.TryParse(StockTextBox.Text, out var stock))
                Product.UnitsInStock = stock;

            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
