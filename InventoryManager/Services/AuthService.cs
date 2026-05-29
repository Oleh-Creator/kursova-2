using System.Security.Cryptography;
using System.Text;
using InventoryManager.Models;

namespace InventoryManager.Services
{
    public static class AuthService
    {
        public static string Hash(string input)
        {
            using var sha = SHA256.Create();
            return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(input)));
        }

        public static bool Login(string login, string password, List<User> users)
        {
            var user = users.FirstOrDefault(u =>
                u.Login.Equals(login, StringComparison.OrdinalIgnoreCase) &&
                u.PasswordHash == Hash(password));

            if (user == null) return false;

            user.LastLoginDate = DateTime.Now;
            return true;
        }

        public static bool Register(string login, string password, List<User> users)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password)) return false;
            if (users.Any(u => u.Login.Equals(login, StringComparison.OrdinalIgnoreCase))) return false;

            users.Add(new User { Login = login.Trim(), PasswordHash = Hash(password), LastLoginDate = DateTime.Now });
            return true;
        }

        public static bool ChangePassword(string login, string oldPassword, string newPassword, List<User> users)
        {
            var user = users.FirstOrDefault(u => u.Login.Equals(login, StringComparison.OrdinalIgnoreCase));
            if (user == null || user.PasswordHash != Hash(oldPassword) || string.IsNullOrWhiteSpace(newPassword)) return false;
            user.PasswordHash = Hash(newPassword);
            return true;
        }

        public static bool DeleteAccount(string login, string password, List<User> users)
        {
            var user = users.FirstOrDefault(u =>
                u.Login.Equals(login, StringComparison.OrdinalIgnoreCase) &&
                u.PasswordHash == Hash(password));

            if (user == null) return false;
            users.Remove(user);
            return true;
        }

        public static void DeleteInactiveUsers(List<User> users)
        {
            DateTime limitDate = DateTime.Now.AddMonths(-3);
            users.RemoveAll(u => u.LastLoginDate < limitDate);
        }
    }
}
