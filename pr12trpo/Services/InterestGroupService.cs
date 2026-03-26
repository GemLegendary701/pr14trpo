using pr12trpo.Data;
using pr12trpo.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr12trpo.Services
{
    public class InterestGroupService
    {
        private readonly AppDbContext _appDbContext = BaseDbService.Instance.Context;
        public ObservableCollection<InterestGroup> interestGroups { get; set; } = new();
        public int Commit() => _appDbContext.SaveChanges();
        public void Add(InterestGroup group)
        {
            var _group = new InterestGroup
            {
                Title = group.Title,
                Description = group.Description
            };
            _appDbContext.Add<InterestGroup>(_group);
            Commit();
            interestGroups.Add(_group);
        }
        public void GetAll()
        {
            var groups = _appDbContext.InterestGroups.ToList();
            interestGroups.Clear();
            foreach (var group in groups)
            {
                interestGroups.Add(group);
            }
        }
       public InterestGroupService()
        {
            GetAll();
        }
        public void Remove(InterestGroup group)
        {
            _appDbContext.Remove<InterestGroup>(group);
            if (Commit() > 0)
            {
                if (interestGroups.Contains(group))
                {
                    interestGroups.Remove(group);
                }
            }
        }
        public void Update(InterestGroup group)
        {
            var existingGroup = _appDbContext.InterestGroups.Find(group.Id);
            if (existingGroup != null)
            {
                existingGroup.Title = group.Title;
                existingGroup.Description = group.Description;
                Commit();
                var groupInList = interestGroups.FirstOrDefault(g => g.Id == group.Id);
                if (groupInList != null)
                {
                    groupInList.Title = group.Title;
                    groupInList.Description = group.Description;
                }
            }
        }
        public bool IsTitleExists(string title)
        {
            return _appDbContext.InterestGroups.Any(g => g.Title.ToLower() == title.ToLower());
        }
    }
}
