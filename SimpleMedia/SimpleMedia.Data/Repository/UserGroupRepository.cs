using SimpleMedia.Data.Models;
using SimpleMedia.Data.Repository.Common;
using SimpleMedia.Data.Repository.Contracts;

namespace SimpleMedia.Data.Repository
{
    public class UserGroupRepository : BaseRepository<UserGroup>, IUserGroupRepository
    {
        public UserGroupRepository(SimpleMediaDbContext dbContext) : base(dbContext)
        {
        }
    }
}
