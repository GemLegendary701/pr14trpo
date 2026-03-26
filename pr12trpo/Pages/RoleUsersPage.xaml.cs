using Microsoft.EntityFrameworkCore;
using pr12trpo.Data;
using pr12trpo.Services;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace pr12trpo.Pages
{
    public partial class RoleUsersPage : Page
    {
        private AppDbContext _db = BaseDbService.Instance.Context;
        private int _roleId;

        public RoleUsersPage(int roleId, string roleTitle)
        {
            InitializeComponent();
            _roleId = roleId;
            RoleTitleText.Text = $"Пользователи с ролью: {roleTitle}";
            LoadUsers();
        }

        private void LoadUsers()
        {
            var users = _db.Users
                .Where(u => u.RoleId == _roleId)
                .Include(u => u.Profile)
                .Select(u => new
                {
                    u.Id,
                    u.Login,
                    u.Name,
                    u.Email,
                    Phone = u.Profile != null ? u.Profile.Phone : ""
                })
                .ToList();

            UsersListView.ItemsSource = users;
        }

        private void GoBack(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}