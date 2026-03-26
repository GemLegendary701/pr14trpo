using Microsoft.EntityFrameworkCore;
using pr12trpo.Data;
using pr12trpo.Models;
using System.Collections.ObjectModel;
using System.Linq;

namespace pr12trpo.Services
{
    public class RoleService
    {
        private AppDbContext _db = BaseDbService.Instance.Context;
        public static ObservableCollection<Role> Roles { get; set; } = new();

        static RoleService()
        {
            LoadRolesStatic();
        }

        public RoleService()
        {
            LoadRoles();
        }

        private static void LoadRolesStatic()
        {
            var db = BaseDbService.Instance.Context;
            var roles = db.Roles.ToList();
            Roles.Clear();
            foreach (var role in roles)
            {
                var roleForDisplay = new Role
                {
                    Id = role.Id,
                    Title = role.Title
                };
                Roles.Add(roleForDisplay);
            }
        }

        public void LoadRoles()
        {
            var roles = _db.Roles.ToList();
            Roles.Clear();
            foreach (var role in roles)
            {
                var roleForDisplay = new Role
                {
                    Id = role.Id,
                    Title = role.Title
                };
                Roles.Add(roleForDisplay);
            }
        }

        public int GetUserCount(int roleId)
        {
            return _db.Users.Count(u => u.RoleId == roleId);
        }

        public void Add(Role role)
        {
            var newRole = new Role
            {
                Title = role.Title
            };
            _db.Roles.Add(newRole);
            _db.SaveChanges();
            Roles.Add(new Role { Id = newRole.Id, Title = newRole.Title });
        }

        public void Update(Role role)
        {
            var existingRole = _db.Roles.Find(role.Id);
            if (existingRole != null)
            {
                existingRole.Title = role.Title;
                _db.SaveChanges();
                var roleToUpdate = Roles.FirstOrDefault(r => r.Id == role.Id);
                if (roleToUpdate != null)
                    roleToUpdate.Title = role.Title;
            }
        }

        public void Remove(Role role)
        {
            var roleToRemove = _db.Roles.Find(role.Id);
            if (roleToRemove != null)
            {
                _db.Roles.Remove(roleToRemove);
                _db.SaveChanges();
                var roleInList = Roles.FirstOrDefault(r => r.Id == role.Id);
                if (roleInList != null)
                    Roles.Remove(roleInList);
            }
        }
    }
}