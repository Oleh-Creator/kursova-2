using System.Windows;
using InventoryManager.Models;
using InventoryManager.Services;

namespace InventoryManager.Views
{
    public partial class LoginWindow : Window
    {
        private readonly string usersPath = "users.json";
        private List<User> users;

        public LoginWindow()
        {
            InitializeComponent();
            users = JsonService.Load<User>(usersPath);
            AuthService.DeleteInactiveUsers(users);
            JsonService.Save(usersPath, users);
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            if (AuthService.Login(LoginBox.Text, PassBox.Password, users))
            {
                JsonService.Save(usersPath, users);
                new MainWindow(LoginBox.Text.Trim()).Show();
                Close();
            }
            else MessageBox.Show("Неправильний логін або пароль.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            if (AuthService.Register(LoginBox.Text, PassBox.Password, users))
            {
                JsonService.Save(usersPath, users);
                MessageBox.Show("Акаунт створено. Тепер натисни «Увійти».", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else MessageBox.Show("Користувач уже існує або поля порожні.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
