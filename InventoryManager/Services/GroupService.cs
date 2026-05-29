using InventoryManager.Models;

namespace InventoryManager.Services
{
    public static class GroupService
    {
        private const string GroupsPath = "groups.json";

        public static List<InventoryGroup> LoadGroups()
        {
            return JsonService.Load<InventoryGroup>(GroupsPath);
        }

        public static void SaveGroups(List<InventoryGroup> groups)
        {
            JsonService.Save(GroupsPath, groups);
        }

        public static List<InventoryGroup> GetUserGroups(string login, List<InventoryGroup> groups)
        {
            string normalizedLogin = login.Trim();

            return groups
                .Where(g => g.Members.Any(m => m.Equals(normalizedLogin, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        public static bool CreateGroup(string groupName, string ownerLogin, List<InventoryGroup> groups)
        {
            if (string.IsNullOrWhiteSpace(groupName))
                return false;

            string cleanGroupName = groupName.Trim();
            string cleanOwner = ownerLogin.Trim();

            if (groups.Any(g => g.Name.Equals(cleanGroupName, StringComparison.OrdinalIgnoreCase)))
                return false;

            groups.Add(new InventoryGroup
            {
                Name = cleanGroupName,
                OwnerLogin = cleanOwner,
                Members = new List<string> { cleanOwner },
                CreatedAt = DateTime.Now
            });

            SaveGroups(groups);
            return true;
        }

        public static string InviteUser(string groupName, string userLogin, List<InventoryGroup> groups, List<User> users)
        {
            if (string.IsNullOrWhiteSpace(groupName))
                return "Не вибрано групу.";

            if (string.IsNullOrWhiteSpace(userLogin))
                return "Введи логін користувача.";

            string cleanGroupName = groupName.Trim();
            string cleanUserLogin = userLogin.Trim();

            var group = groups.FirstOrDefault(g => g.Name.Equals(cleanGroupName, StringComparison.OrdinalIgnoreCase));
            if (group == null)
                return "Групу не знайдено.";

            var user = users.FirstOrDefault(u => u.Login.Equals(cleanUserLogin, StringComparison.OrdinalIgnoreCase));
            if (user == null)
                return "Користувача з таким логіном не знайдено. Спочатку він має зареєструватися.";

            bool alreadyMember = group.Members.Any(m => m.Equals(user.Login, StringComparison.OrdinalIgnoreCase));
            if (alreadyMember)
                return "Цей користувач уже є в групі.";

            group.Members.Add(user.Login);
            SaveGroups(groups);

            return "";
        }


        public static string RemoveUserFromGroup(string groupName, string ownerLogin, string userLogin, List<InventoryGroup> groups)
        {
            if (string.IsNullOrWhiteSpace(groupName))
                return "Не вибрано групу.";

            if (string.IsNullOrWhiteSpace(userLogin))
                return "Не вибрано користувача.";

            string cleanGroupName = groupName.Trim();
            string cleanOwner = ownerLogin.Trim();
            string cleanUserLogin = userLogin.Replace(" (власник)", "").Trim();

            var group = groups.FirstOrDefault(g => g.Name.Equals(cleanGroupName, StringComparison.OrdinalIgnoreCase));
            if (group == null)
                return "Групу не знайдено.";

            if (!group.OwnerLogin.Equals(cleanOwner, StringComparison.OrdinalIgnoreCase))
                return "Видаляти користувачів може тільки власник групи.";

            if (group.OwnerLogin.Equals(cleanUserLogin, StringComparison.OrdinalIgnoreCase))
                return "Власника групи не можна видалити.";

            var member = group.Members.FirstOrDefault(m => m.Equals(cleanUserLogin, StringComparison.OrdinalIgnoreCase));
            if (member == null)
                return "Користувача немає в цій групі.";

            group.Members.Remove(member);
            SaveGroups(groups);

            return "";
        }

        public static string MakeSafeFileName(string value)
        {
            string safe = string.Concat(value.Where(ch => char.IsLetterOrDigit(ch) || ch == '_' || ch == '-'));

            if (string.IsNullOrWhiteSpace(safe))
                safe = "default";

            return safe;
        }
    }
}
