using System;
using System.Windows;
using System.Windows.Controls;
using pr12trpo.Models;
using pr12trpo.Services;

namespace pr12trpo.Pages
{
    public partial class UserFormPage : Page
    {
        private UserService _userService = new();
        public User CurrentUser { get; set; }
        private bool _isEditMode = false;

        public UserFormPage()
        {
            InitializeComponent();
            CurrentUser = new User();
            CurrentUser.CreatedAt = DateTime.Now;
            CurrentUser.RoleId = 1;
            CurrentUser.Profile = new UserProfile();
            TitleText.Text = "Добавление пользователя";
            DataContext = this;
        }
        public UserFormPage(User editUser)
        {
            InitializeComponent();
            CurrentUser = editUser;
            if (CurrentUser.Profile == null)
                CurrentUser.Profile = new UserProfile();
            _isEditMode = true;
            TitleText.Text = "Редактирование пользователя";
            PasswordPanel.Visibility = Visibility.Collapsed;
            DataContext = this;
            foreach (var item in RoleComboBox.Items)
            {
                var role = item as Role;
                if (role != null && role.Id == CurrentUser.RoleId)
                {
                    RoleComboBox.SelectedItem = item;
                    break;
                }
            }
        }

        private void SaveUser(object sender, RoutedEventArgs e)
        {
            try
            {
                string login = LoginBox.Text.Trim();
                string name = NameBox.Text.Trim();
                string email = EmailBox.Text.Trim();
                string password = PasswordBox.Password;
                string confirmPassword = ConfirmPasswordBox.Password;

                if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
                {
                    MessageBox.Show("Заполните все поля");
                    return;
                }

                if (login.Length < 5)
                {
                    MessageBox.Show("Логин должен быть минимум 5 символов");
                    return;
                }

                if (_userService.IsLoginExists(login, CurrentUser.Id))
                {
                    MessageBox.Show("Такой логин уже существует");
                    return;
                }

                if (!email.Contains("@"))
                {
                    MessageBox.Show("Email должен содержать символ @");
                    return;
                }

                if (_userService.IsEmailExists(email, CurrentUser.Id))
                {
                    MessageBox.Show("Такой email уже существует");
                    return;
                }

                if (RoleComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Выберите роль пользователя");
                    return;
                }

                if (!_isEditMode)
                {
                    if (string.IsNullOrWhiteSpace(password))
                    {
                        MessageBox.Show("Введите пароль");
                        return;
                    }

                    if (password.Length < 8)
                    {
                        MessageBox.Show("Пароль должен быть не менее 8 символов");
                        return;
                    }

                    bool hasDigit = false, hasLower = false, hasUpper = false;
                    foreach (char c in password)
                    {
                        if (c >= '0' && c <= '9') hasDigit = true;
                        else if (c >= 'a' && c <= 'z') hasLower = true;
                        else if (c >= 'A' && c <= 'Z') hasUpper = true;
                    }

                    if (!hasDigit || !hasLower || !hasUpper)
                    {
                        MessageBox.Show("Пароль должен содержать цифры, заглавные и строчные буквы");
                        return;
                    }

                    if (password != confirmPassword)
                    {
                        MessageBox.Show("Пароли не совпадают");
                        return;
                    }

                    CurrentUser.Password = password;
                }
                if (CreatedAtPicker.SelectedDate < DateTime.Now.Date)
                {
                    MessageBox.Show("Дата создания не может быть раньше текущей");
                    return;
                }
                CurrentUser.Login = login;
                CurrentUser.Name = name;
                CurrentUser.Email = email;

                var selectedRole = (Role)RoleComboBox.SelectedItem;

                if (_isEditMode && CurrentUser.RoleId == selectedRole.Id)
                {
                    MessageBox.Show("У пользователя уже стоит эта роль");
                    return;
                }

                CurrentUser.RoleId = selectedRole.Id;
                CurrentUser.Role = null;

                if (CurrentUser.Profile != null)
                {
                    CurrentUser.Profile.Phone = PhoneBox.Text.Trim();
                    CurrentUser.Profile.Bio = BioBox.Text.Trim();
                    CurrentUser.Profile.AvatarUrl = AvatarUrlBox.Text.Trim();

                    if (BirthdayPicker.SelectedDate.HasValue)
                    {
                        CurrentUser.Profile.Birthday = BirthdayPicker.SelectedDate.Value;

                    }
                }
                if (_isEditMode)
                {
                    _userService.Update(CurrentUser);
                    MessageBox.Show("Данные обновлены");
                }
                else
                {
                    _userService.Add(CurrentUser);
                    MessageBox.Show("Пользователь добавлен");
                }
                NavigationService.GoBack();
            }
            catch (Exception)
            {
                MessageBox.Show("Ошибка сохранения");
            }
        }
        private void GoBack(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}