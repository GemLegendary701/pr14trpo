using Microsoft.EntityFrameworkCore;
using pr12trpo.Data;
using pr12trpo.Models;
using System.Collections.ObjectModel;
using System.Linq;

namespace pr12trpo.Services
{
    public class UserService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public ObservableCollection<User> Users { get; set; } = new();

        public UserService()
        {
            LoadUsers();
        }

        public void LoadUsers()
        {
            var users = _db.Users
                .Include(u => u.Role)
                .Include(u => u.Profile)
                .ToList();
            Users.Clear();
            foreach (var user in users)
            {
                Users.Add(user);
            }
        }

        public void Refresh()
        {
            LoadUsers();
        }

        public void Add(User user)
        {
            var newUser = new User
            {
                Login = user.Login,
                Name = user.Name,
                Email = user.Email,
                Password = user.Password,
                CreatedAt = user.CreatedAt,
                RoleId = user.RoleId
            };
            _db.Users.Add(newUser);
            _db.SaveChanges();

            if (user.Profile != null && !string.IsNullOrWhiteSpace(user.Profile.Phone))
            {
                var profile = new UserProfile
                {
                    UserId = newUser.Id,
                    Phone = user.Profile.Phone,
                    Birthday = user.Profile.Birthday,
                    AvatarUrl = user.Profile.AvatarUrl,
                    Bio = user.Profile.Bio
                };
                _db.UserProfiles.Add(profile);
                _db.SaveChanges();
            }

            Refresh();
        }

        public void Update(User user)
        {
            var existingUser = _db.Users
                .Include(u => u.Profile)
                .FirstOrDefault(u => u.Id == user.Id);

            if (existingUser != null)
            {
                existingUser.Login = user.Login;
                existingUser.Name = user.Name;
                existingUser.Email = user.Email;
                existingUser.RoleId = user.RoleId;

                if (user.Profile != null && !string.IsNullOrWhiteSpace(user.Profile.Phone))
                {
                    if (existingUser.Profile == null)
                    {
                        existingUser.Profile = new UserProfile
                        {
                            UserId = existingUser.Id,
                            Phone = user.Profile.Phone,
                            Birthday = user.Profile.Birthday,
                            AvatarUrl = user.Profile.AvatarUrl,
                            Bio = user.Profile.Bio
                        };
                    }
                    else
                    {
                        existingUser.Profile.Phone = user.Profile.Phone;
                        existingUser.Profile.Birthday = user.Profile.Birthday;
                        existingUser.Profile.AvatarUrl = user.Profile.AvatarUrl;
                        existingUser.Profile.Bio = user.Profile.Bio;
                    }
                }

                _db.SaveChanges();
                Refresh();
            }
        }

        public void Remove(User user)
        {
            var userToRemove = _db.Users.Find(user.Id);
            if (userToRemove != null)
            {
                _db.Users.Remove(userToRemove);
                _db.SaveChanges();
                Refresh();
            }
        }

        public bool IsLoginExists(string login, int currentUserId)
        {
            return _db.Users.Any(u => u.Login.ToLower() == login.ToLower() && u.Id != currentUserId);
        }

        public bool IsEmailExists(string email, int currentUserId)
        {
            return _db.Users.Any(u => u.Email.ToLower() == email.ToLower() && u.Id != currentUserId);
        }
    }
}