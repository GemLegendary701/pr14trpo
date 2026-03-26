using Microsoft.EntityFrameworkCore;
using pr12trpo.Data;
using pr12trpo.Models;
using pr12trpo.Services;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace pr12trpo.Pages
{
    public partial class GroupMembersPage : Page
    {
        private AppDbContext _db = BaseDbService.Instance.Context;
        private InterestGroup _group;

        public GroupMembersPage(InterestGroup group)
        {
            InitializeComponent();
            _group = group;
            GroupTitleText.Text = $"Участники группы: {group.Title}";
            this.Loaded += (s, e) => LoadMembers();
        }

        private void LoadMembers()
        {
            var members = _db.UserInterestGroups
                .Where(uig => uig.InterestGroupId == _group.Id)
                .Include(uig => uig.User)
                    .ThenInclude(u => u.Profile)
                .Select(uig => new
                {
                    uig.User.Id,
                    uig.User.Name,
                    uig.User.Login,
                    uig.User.Email,
                    Phone = uig.User.Profile != null ? uig.User.Profile.Phone : "",
                    Birthday = uig.User.Profile != null ? uig.User.Profile.Birthday : (DateTime?)null,
                    Bio = uig.User.Profile != null ? uig.User.Profile.Bio : "",
                    uig.JoinedAt,
                    Status = uig.IsModerator ? "Модератор" : "Участник"
                })
                .ToList();

            MembersListView.ItemsSource = members;
        }

        private void AddMember(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddMemberToGroupPage(this, _group));
        }

        public void Refresh()
        {
            LoadMembers();
        }

        private void GoBack(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}