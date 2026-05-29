using System.Windows;
using InventoryManager.Models;

namespace InventoryManager.Views
{
    public partial class StatisticsWindow : Window
    {
        public StatisticsWindow(List<Product> products)
        {
            InitializeComponent();

            ProductsCountText.Text = products.Count.ToString();
            QuantityText.Text = products.Sum(p => p.Quantity).ToString();
            TotalValueText.Text = products.Sum(p => p.Total).ToString("0.00") + " ₴";

            CategoryGrid.ItemsSource = products
                .GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, Count = g.Count(), TotalValue = g.Sum(p => p.Total).ToString("0.00") + " ₴" })
                .ToList();
        }
    }
}
