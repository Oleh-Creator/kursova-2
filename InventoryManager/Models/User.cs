namespace InventoryManager.Models
{
    public class User
    {
        public string Login { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public DateTime LastLoginDate { get; set; } = DateTime.Now;
    }
}
