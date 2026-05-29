using System.Windows;

namespace InventoryManager.Views
{
    public partial class InviteDialog : Window
    {
        public string UserLogin { get; private set; } = "";

        public InviteDialog(string groupName)
        {
            InitializeComponent();
            GroupNameText.Text = $"Група: {groupName}";
        }

        private void Invite_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UserLoginBox.Text))
            {
                MessageBox.Show("Введи логін користувача.");
                return;
            }

            UserLogin = UserLoginBox.Text.Trim();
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
