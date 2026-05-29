using System.Windows;

namespace InventoryManager.Views
{
    public partial class GroupDialog : Window
    {
        public string GroupNameValue { get; private set; } = "";

        public GroupDialog()
        {
            InitializeComponent();
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(GroupNameBox.Text))
            {
                MessageBox.Show("Введи назву групи.");
                return;
            }

            GroupNameValue = GroupNameBox.Text.Trim();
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
