using pr12trpo.Models;
using pr12trpo.Services;
using System;
using System.Windows;
using System.Windows.Controls;

namespace pr12trpo.Pages
{
    public partial class InterestGroupFormPage : Page
    {
        private InterestGroupService _groupService = new();
        private InterestGroup _currentGroup;
        private bool _isEditMode = false;
        private InterestGroupsPage _parentPage;
        public InterestGroupFormPage(InterestGroupsPage parentPage)
        {
            InitializeComponent();
            _parentPage = parentPage;
            _currentGroup = new InterestGroup();
            TitleText.Text = "Добавление группы интересов";
            DataContext = this;
        }
        public InterestGroupFormPage(InterestGroupsPage parentPage, InterestGroup group)
        {
            InitializeComponent();
            _parentPage = parentPage;
            _currentGroup = group;
            _isEditMode = true;
            TitleText.Text = "Редактирование группы интересов";
            TitleBox.Text = group.Title;
            DescriptionBox.Text = group.Description;

            DataContext = this;
        }

        private void SaveGroup(object sender, RoutedEventArgs e)
        {
            try
            {
                string title = TitleBox.Text.Trim();
                string description = DescriptionBox.Text.Trim();
                if (string.IsNullOrWhiteSpace(title))
                {
                    MessageBox.Show("Введите название группы");
                    return;
                }

                if (title.Length < 3)
                {
                    MessageBox.Show("Название группы должно быть не менее 3 символов");
                    return;
                }

                _currentGroup.Title = title;
                _currentGroup.Description = description;

                if (_isEditMode)
                {
                    _groupService.Update(_currentGroup);
                    MessageBox.Show("Группа успешно обновлена");
                }
                else
                {
                    _groupService.Add(_currentGroup);
                    MessageBox.Show("Группа успешно добавлена");
                }
                _parentPage?.Refresh();

                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления группы");
            }
        }

        private void GoBack(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}