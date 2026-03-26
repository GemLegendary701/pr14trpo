using pr12trpo.Data;
using pr12trpo.Models;
using pr12trpo.Services;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace pr12trpo.Pages
{
    public partial class InterestGroupsPage : Page
    {
        private InterestGroupService _groupService = new();
        private AppDbContext _db = BaseDbService.Instance.Context;

        public InterestGroupsPage()
        {
            InitializeComponent();
            Refresh();
        }

        public void Refresh()
        {
            LoadGroups();
        }

        private void LoadGroups()
        {
            _groupService.GetAll();
            var groupsWithCount = _groupService.interestGroups.Select(g => new
            {
                Group = g,
                MembersCount = _db.UserInterestGroups.Count(uig => uig.InterestGroupId == g.Id)
            }).ToList();

            GroupsListView.ItemsSource = groupsWithCount;
        }

        private void AddGroup(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new InterestGroupFormPage(this));
        }

        private void EditGroup(object sender, MouseButtonEventArgs e)
        {
            if (GroupsListView.SelectedItem == null) return;

            dynamic selected = GroupsListView.SelectedItem;
            InterestGroup selectedGroup = selected.Group;
            NavigationService.Navigate(new InterestGroupFormPage(this, selectedGroup));
        }
        private void ViewMembers(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            int groupId = (int)button.Tag;

            var group = _groupService.interestGroups.FirstOrDefault(g => g.Id == groupId);

            if (group != null)
            {
                NavigationService.Navigate(new GroupMembersPage(group));
            }
        }
        private void DeleteGroup(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            int groupId = (int)button.Tag;

            var group = _groupService.interestGroups.FirstOrDefault(g => g.Id == groupId);

            if (group == null) return;
            try
            {
                _groupService.Remove(group);
                MessageBox.Show("Группа успешно удалена");
                Refresh();
            }
            catch (Exception)
            {
                MessageBox.Show($"Ошибка при удалении");
            }
        }

        private void GoBack(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}