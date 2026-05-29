using System.Windows;
using InventoryManager.Models;
using InventoryManager.Services;

namespace InventoryManager.Views
{
    public partial class ProfileWindow : Window
    {
        private readonly string login;
        private readonly string usersPath = "users.json";
        private readonly List<User> users;

        public ProfileWindow(string login)
        {
            InitializeComponent();
            this.login = login;
            users = JsonService.Load<User>(usersPath);
            LoginText.Text = $"Логін: {login}";
        }

        private void ChangePassword_Click(object sender, RoutedEventArgs e)
        {
            if (AuthService.ChangePassword(login, OldPassBox.Password, NewPassBox.Password, users))
            {
                JsonService.Save(usersPath, users);
                MessageBox.Show("Пароль змінено.");
                Close();
            }
            else MessageBox.Show("Не вдалося змінити пароль. Перевір старий пароль.");
        }

        private void DeleteAccount_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Ти точно хочеш видалити акаунт?", "Підтвердження видалення", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes) return;

            if (AuthService.DeleteAccount(login, OldPassBox.Password, users))
            {
                JsonService.Save(usersPath, users);
                MessageBox.Show("Акаунт видалено. Програму буде закрито.");
                Application.Current.Shutdown();
            }
            else MessageBox.Show("Щоб видалити акаунт, введи правильний старий пароль.");
        }
    }
}
