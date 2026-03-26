using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using pr12trpo.Models;
using pr12trpo.Services;

namespace pr12trpo.Pages
{
    public partial class RoleListPage : Page
    {
        private RoleService _roleService = new();

        public RoleListPage()
        {
            InitializeComponent();
            LoadRoles();
        }

        private void LoadRoles()
        {
            var roles = RoleService.Roles.ToList();
            var rolesWithCount = roles.Select(r => new
            {
                Role = r,
                UserCount = _roleService.GetUserCount(r.Id)
            }).ToList();

            RolesListView.ItemsSource = rolesWithCount;
        }

        private void ViewRoleUsers(object sender, MouseButtonEventArgs e)
        {
            if (RolesListView.SelectedItem == null)
            {
                MessageBox.Show("Выберите роль из списка");
                return;
            }

            dynamic selected = RolesListView.SelectedItem;
            Role selectedRole = selected.Role;
            NavigationService.Navigate(new RoleUsersPage(selectedRole.Id, selectedRole.Title));
        }

        private void GoBack(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}