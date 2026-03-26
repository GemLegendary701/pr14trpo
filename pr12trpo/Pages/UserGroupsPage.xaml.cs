using pr12trpo.Data;
using pr12trpo.Models;
using pr12trpo.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.EntityFrameworkCore;
namespace pr12trpo.Pages
{
    /// <summary>
    /// Логика взаимодействия для UserGroupsPage.xaml
    /// </summary>
    public partial class UserGroupsPage : Page
    {
        private AppDbContext _db = BaseDbService.Instance.Context;
        private User _user;

        public UserGroupsPage(User user)
        {
            InitializeComponent();
            _user = user;
            UserTitleText.Text = $"Группы пользователя: {user.Name} ({user.Login})";
            LoadUserGroups();
        }

        private void LoadUserGroups()
        {
            var groups = _db.UserInterestGroups
                .Where(uig => uig.UserId == _user.Id)
                .Include(uig => uig.InterestGroup)
                .Select(uig => new
                {
                    GroupId = uig.InterestGroup.Id,
                    GroupTitle = uig.InterestGroup.Title ?? "",
                    GroupDescription = uig.InterestGroup.Description ?? "",
                    uig.JoinedAt,
                    Status = uig.IsModerator ? "Модератор" : "Участник"
                })
                .ToList();

            GroupsListView.ItemsSource = groups;
        }

        private void GoBack(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
