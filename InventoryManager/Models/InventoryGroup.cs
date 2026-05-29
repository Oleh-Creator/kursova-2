namespace InventoryManager.Models
{
    public class InventoryGroup
    {
        public string Name { get; set; } = "";
        public string OwnerLogin { get; set; } = "";
        public List<string> Members { get; set; } = new();
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
