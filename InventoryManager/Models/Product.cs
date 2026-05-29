namespace InventoryManager.Models
{
    public class Product
    {
        public string Name { get; set; } = "";
        public string Category { get; set; } = "Інше";
        public double Price { get; set; }
        public int Quantity { get; set; } = 1;
        public double Total => Price * Quantity;
    }
}
