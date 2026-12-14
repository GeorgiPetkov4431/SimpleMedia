using SimpleMedia.Data.Models;
using SimpleMedia.Data.Repository.Common;
using SimpleMedia.Data.Repository.Contracts;

namespace SimpleMedia.Data.Repository
{
    public class PostRepository : BaseRepository<Post>, IPostRepository
    {
        public PostRepository(SimpleMediaDbContext dbContext) : base(dbContext)
        {
        }
    }
}
