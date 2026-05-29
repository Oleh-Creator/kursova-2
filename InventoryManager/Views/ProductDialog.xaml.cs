using System.Globalization;
using System.Windows;
using InventoryManager.Models;

namespace InventoryManager.Views
{
    public partial class ProductDialog : Window
    {
        public Product Product { get; private set; }

        public ProductDialog(Product? product = null)
        {
            InitializeComponent();

            CategoryBox.ItemsSource = new List<string> { "Електроніка", "Одяг", "Продукти", "Канцелярія", "Побутова хімія", "Інше" };

            Product = product == null ? new Product() : new Product
            {
                Name = product.Name,
                Category = product.Category,
                Price = product.Price,
                Quantity = product.Quantity
            };

            NameBox.Text = Product.Name;
            CategoryBox.SelectedItem = string.IsNullOrWhiteSpace(Product.Category) ? "Інше" : Product.Category;
            PriceBox.Text = Product.Price == 0 ? "" : Product.Price.ToString(CultureInfo.InvariantCulture);
            QuantityBox.Text = Product.Quantity <= 0 ? "1" : Product.Quantity.ToString();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введи назву товару.", "Валідація", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var priceText = PriceBox.Text.Replace(',', '.');
            if (!double.TryParse(priceText, NumberStyles.Any, CultureInfo.InvariantCulture, out double price) || price <= 0)
            {
                MessageBox.Show("Ціна має бути числом більше 0.", "Валідація", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(QuantityBox.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Кількість має бути цілим числом більше 0.", "Валідація", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Product.Name = NameBox.Text.Trim();
            Product.Category = CategoryBox.SelectedItem?.ToString() ?? "Інше";
            Product.Price = price;
            Product.Quantity = quantity;

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
