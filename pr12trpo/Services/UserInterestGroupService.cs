using pr12trpo.Data;
using pr12trpo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr12trpo.Services
{
    public class UserInterestGroupService
    {
        private readonly AppDbContext _appDbContext = BaseDbService.Instance.Context;
        public void Add(UserInterestGroup userInterestGroup)
        {
            var _userInterestGroup = new UserInterestGroup()
            {
                InterestGroupId = userInterestGroup.InterestGroupId,
                InterestGroup = userInterestGroup.InterestGroup,
                UserId = userInterestGroup.UserId,
                User = userInterestGroup.User,
                JoinedAt = userInterestGroup.JoinedAt,
                IsModerator = userInterestGroup.IsModerator
            };
            _appDbContext.Add<UserInterestGroup>(_userInterestGroup);
            _appDbContext.SaveChanges();
        }
    }
}