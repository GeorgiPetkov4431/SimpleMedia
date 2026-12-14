using SimpleMedia.Data.Models;
using SimpleMedia.Data.Repository.Common;
using SimpleMedia.Data.Repository.Contracts;

namespace SimpleMedia.Data.Repository
{
    public class LikeRepository : BaseRepository<PostLike>, ILikeRepository
    {
        public LikeRepository(SimpleMediaDbContext dbContext) : base(dbContext)
        {
        }
    }
}
