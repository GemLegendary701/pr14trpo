using pr12trpo.Data;
using pr12trpo.Models;
using pr12trpo.Services;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace pr12trpo.Pages
{
    public partial class AddMemberToGroupPage : Page
    {
        private AppDbContext _db = BaseDbService.Instance.Context;
        private UserInterestGroupService _membershipService = new();
        private InterestGroup _group;
        private GroupMembersPage _parentPage;
        public AddMemberToGroupPage(GroupMembersPage parentPage, InterestGroup group)
        {
            InitializeComponent();
            _parentPage = parentPage;
            _group = group;
            TitleText.Text = $"Добавление участника в группу: {group.Title}";
            JoinedAtPicker.SelectedDate = DateTime.Now;
            LoadUsers();
        }

        private void LoadUsers()
        {
            var usersInGroup = _db.UserInterestGroups
                .Where(uig => uig.InterestGroupId == _group.Id)
                .Select(uig => uig.UserId)
                .ToList();

            var availableUsers = _db.Users
                .Where(u => !usersInGroup.Contains(u.Id))
                .ToList();

            UserComboBox.ItemsSource = availableUsers;
            UserComboBox.DisplayMemberPath = "Name";

            if (availableUsers.Any())
            {
                UserComboBox.SelectedIndex = 0;
            }
        }

        private void SaveMember(object sender, RoutedEventArgs e)
        {
            try
            {
                if (UserComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Выберите пользователя");
                    return;
                }

                if (JoinedAtPicker.SelectedDate == null)
                {
                    MessageBox.Show("Выберите дату вступления");
                    return;
                }

                var selectedUser = (User)UserComboBox.SelectedItem;
                var selectedRole = (ComboBoxItem)RoleComboBox.SelectedItem;
                bool isModerator = selectedRole.Content.ToString() == "Модератор";

                var userGroup = new UserInterestGroup
                {
                    UserId = selectedUser.Id,
                    InterestGroupId = _group.Id,
                    JoinedAt = JoinedAtPicker.SelectedDate.Value,
                    IsModerator = isModerator
                };

                _membershipService.Add(userGroup);
                _parentPage?.Refresh();
                MessageBox.Show("Пользователь успешно добавлен в группу");
                NavigationService.GoBack();
            }
            catch (Exception)
            {
                MessageBox.Show($"Ошибка добавления пользователя");
            }
        }

        private void GoBack(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}