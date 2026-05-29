using System.IO;
using System.Windows;
using InventoryManager.Models;
using InventoryManager.Services;
using InventoryManager.Views;

namespace InventoryManager
{
    public partial class MainWindow : Window
    {
        private readonly string currentLogin;

        private List<Product> products = new();
        private List<InventoryGroup> groups = new();

        private string currentProductsPath = "";
        private string currentWorkspace = "Мої товари";

        public MainWindow(string login)
        {
            InitializeComponent();

            currentLogin = login;
            UserText.Text = $"Користувач: {currentLogin}";

            CategoryFilter.ItemsSource = new List<string>
            {
                "Усі",
                "Електроніка",
                "Одяг",
                "Продукти",
                "Канцелярія",
                "Побутова хімія",
                "Інше"
            };
            CategoryFilter.SelectedIndex = 0;

            LoadGroups();
            LoadWorkspaceList();

            if (WorkspaceComboBox.Items.Count > 0)
                WorkspaceComboBox.SelectedIndex = 0;
        }

        private void LoadGroups()
        {
            groups = GroupService.LoadGroups();
        }

        private void LoadWorkspaceList()
        {
            var items = new List<string> { "Мої товари" };
            items.AddRange(GroupService.GetUserGroups(currentLogin, groups).Select(g => $"Група: {g.Name}"));

            WorkspaceComboBox.ItemsSource = items;
        }

        private void Workspace_Changed(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (WorkspaceComboBox.SelectedItem == null)
                return;

            currentWorkspace = WorkspaceComboBox.SelectedItem.ToString() ?? "Мої товари";
            LoadProductsForWorkspace();
        }

        private void LoadProductsForWorkspace()
        {
            currentProductsPath = GetProductsPathByWorkspace(currentWorkspace);
            products = JsonService.Load<Product>(currentProductsPath);

            WorkspaceText.Text = currentWorkspace == "Мої товари"
                ? "Особисті товари користувача"
                : $"Спільна база товарів — {currentWorkspace}";

            Refresh();
            UpdateMembersList();
        }

        private string GetProductsPathByWorkspace(string workspace)
        {
            if (workspace == "Мої товари")
            {
                Directory.CreateDirectory("UserProducts");
                string safeLogin = GroupService.MakeSafeFileName(currentLogin);
                return Path.Combine("UserProducts", $"products_{safeLogin}.json");
            }

            string groupName = workspace.Replace("Група: ", "");
            Directory.CreateDirectory("GroupProducts");
            string safeGroupName = GroupService.MakeSafeFileName(groupName);
            return Path.Combine("GroupProducts", $"group_{safeGroupName}.json");
        }

        private void AutoSave()
        {
            if (!string.IsNullOrWhiteSpace(currentProductsPath))
                JsonService.Save(currentProductsPath, products);
        }

private void UpdateMembersList()
{
    if (currentWorkspace == "Мої товари")
    {
        MembersCard.Visibility = Visibility.Collapsed;
        MembersListBox.ItemsSource = null;
        RemoveMemberButton.Visibility = Visibility.Collapsed;
        RemoveMemberButton.IsEnabled = false;
        return;
    }

    MembersCard.Visibility = Visibility.Visible;

    string groupName = currentWorkspace.Replace("Група: ", "").Trim();
    LoadGroups();

    var group = groups.FirstOrDefault(g =>
        g.Name.Equals(groupName, StringComparison.OrdinalIgnoreCase));

    if (group == null)
    {
        MembersHintText.Text = "Групу не знайдено.";
        MembersListBox.ItemsSource = new List<string> { "Групу не знайдено" };
        RemoveMemberButton.Visibility = Visibility.Collapsed;
        RemoveMemberButton.IsEnabled = false;
        return;
    }

    if (group.Members == null)
        group.Members = new List<string>();

    if (!group.Members.Any(m => m.Equals(group.OwnerLogin, StringComparison.OrdinalIgnoreCase)))
        group.Members.Insert(0, group.OwnerLogin);

    bool isOwner = group.OwnerLogin.Equals(currentLogin, StringComparison.OrdinalIgnoreCase);

    MembersHintText.Text = isOwner
        ? "Ти власник групи. Можеш видаляти учасників, окрім себе."
        : "Ти учасник групи. Видаляти користувачів може тільки власник.";

    var membersToShow = group.Members
        .Where(m => !string.IsNullOrWhiteSpace(m))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .Select(member => member.Equals(group.OwnerLogin, StringComparison.OrdinalIgnoreCase)
            ? member + " (власник)"
            : member)
        .ToList();

    MembersListBox.ItemsSource = membersToShow;

    RemoveMemberButton.Visibility = isOwner ? Visibility.Visible : Visibility.Collapsed;
    RemoveMemberButton.IsEnabled = isOwner;
}

        private void CreateGroup_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new GroupDialog { Owner = this };

            if (dialog.ShowDialog() == true)
            {
                LoadGroups();

                if (GroupService.CreateGroup(dialog.GroupNameValue, currentLogin, groups))
                {
                    LoadGroups();
                    LoadWorkspaceList();

                    string createdGroupItem = $"Група: {dialog.GroupNameValue}";
                    WorkspaceComboBox.SelectedItem = createdGroupItem;

                    if (WorkspaceComboBox.SelectedItem == null)
                        WorkspaceComboBox.SelectedIndex = 0;

                    UpdateMembersList();
                    MessageBox.Show("Групу створено.");
                }
                else
                {
                    MessageBox.Show("Не вдалося створити групу. Перевір, чи назва не порожня і чи такої групи ще немає.");
                }
            }
        }

        private void InviteUser_Click(object sender, RoutedEventArgs e)
        {
            if (currentWorkspace == "Мої товари")
            {
                MessageBox.Show("Спочатку вибери групу, у яку хочеш запросити користувача.");
                return;
            }

            string groupName = currentWorkspace.Replace("Група: ", "");
            var dialog = new InviteDialog(groupName) { Owner = this };

            if (dialog.ShowDialog() == true)
            {
                LoadGroups();
                var users = JsonService.Load<User>("users.json");

                string error = GroupService.InviteUser(groupName, dialog.UserLogin, groups, users);

                if (string.IsNullOrWhiteSpace(error))
                {
                    LoadGroups();
                    LoadWorkspaceList();
                    WorkspaceComboBox.SelectedItem = currentWorkspace;
                    UpdateMembersList();
                    MessageBox.Show("Користувача додано до групи.");
                }
                else
                {
                    MessageBox.Show(error, "Запрошення не виконано", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ProductDialog { Owner = this };

            if (dialog.ShowDialog() == true)
            {
                products.Add(dialog.Product);
                AutoSave();
                Refresh();
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsGrid.SelectedItem is not Product selected)
            {
                MessageBox.Show("Оберіть товар для редагування.");
                return;
            }

            var dialog = new ProductDialog(selected) { Owner = this };

            if (dialog.ShowDialog() == true)
            {
                selected.Name = dialog.Product.Name;
                selected.Category = dialog.Product.Category;
                selected.Price = dialog.Product.Price;
                selected.Quantity = dialog.Product.Quantity;

                AutoSave();
                Refresh();
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsGrid.SelectedItem is Product selected)
            {
                products.Remove(selected);
                AutoSave();
                Refresh();
            }
            else
            {
                MessageBox.Show("Оберіть товар для видалення.");
            }
        }

        private void RemoveMember_Click(object sender, RoutedEventArgs e)
        {
            if (currentWorkspace == "Мої товари")
            {
                MessageBox.Show("В особистому списку немає учасників групи.");
                return;
            }

            if (MembersListBox.SelectedItem == null)
            {
                MessageBox.Show("Оберіть користувача зі списку учасників.");
                return;
            }

            string selectedMember = MembersListBox.SelectedItem.ToString() ?? "";
            string groupName = currentWorkspace.Replace("Група: ", "");

            var confirm = MessageBox.Show(
                $"Видалити користувача «{selectedMember.Replace(" (власник)", "")}» з групи?",
                "Підтвердження",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes)
                return;

            LoadGroups();
            string error = GroupService.RemoveUserFromGroup(groupName, currentLogin, selectedMember, groups);

            if (string.IsNullOrWhiteSpace(error))
            {
                LoadGroups();
                UpdateMembersList();
                MessageBox.Show("Користувача видалено з групи.");
            }
            else
            {
                MessageBox.Show(error, "Видалення не виконано", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            var search = SearchBox.Text?.Trim().ToLower() ?? "";
            var category = CategoryFilter.SelectedItem?.ToString() ?? "Усі";

            var filtered = products.Where(p =>
                p.Name.ToLower().Contains(search) &&
                (category == "Усі" || p.Category == category)
            ).ToList();

            ProductsGrid.ItemsSource = filtered;
            CountText.Text = filtered.Count.ToString();
            TotalText.Text = filtered.Sum(p => p.Total).ToString("0.00") + " ₴";
        }

        private void Refresh()
        {
            ApplyFilter();
        }

        private void Statistics_Click(object sender, RoutedEventArgs e)
        {
            new StatisticsWindow(products) { Owner = this }.ShowDialog();
        }

        private void Profile_Click(object sender, RoutedEventArgs e)
        {
            new ProfileWindow(currentLogin) { Owner = this }.ShowDialog();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }
    }
}
