using pr12trpo.Models;
using pr12trpo.Services;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace pr12trpo.Pages
{
    public partial class MainPage : Page
    {
        public UserService Service { get; set; } = new();

        public MainPage()
        {
            InitializeComponent();
            Loaded += MainPage_Loaded;
        }

        private void MainPage_Loaded(object sender, RoutedEventArgs e)
        {
            Service.Refresh();
            UsersListView.ItemsSource = Service.Users;
        }

        private void EditUser(object sender, MouseButtonEventArgs e)
        {
            if (UsersListView.SelectedItem == null)
            {
                MessageBox.Show("Выберите пользователя из списка");
                return;
            }
            var selectedUser = (User)UsersListView.SelectedItem;
            NavigationService.Navigate(new UserFormPage(selectedUser));
        }

        private void DeleteUser(object sender, EventArgs e)
        {
            if (UsersListView.SelectedItem == null)
            {
                MessageBox.Show("Выберите пользователя для удаления");
                return;
            }
            var selectedUser = (User)UsersListView.SelectedItem;
            Service.Remove(selectedUser);
            MessageBox.Show("Пользователь удален");
        }
        private void ViewUserGroups(object sender, RoutedEventArgs e)
        {
            if (UsersListView.SelectedItem == null)
            {
                MessageBox.Show("Выберите пользователя из списка");
                return;
            }
            var selectedUser = (User)UsersListView.SelectedItem;
            NavigationService.Navigate(new UserGroupsPage(selectedUser));
        }
        private void GoToForm(object sender, EventArgs e)
        {
            NavigationService.Navigate(new UserFormPage());
        }
    }
}