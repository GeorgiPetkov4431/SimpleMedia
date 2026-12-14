using SimpleMedia.Data.Models;
using SimpleMedia.Data.Repository.Common;
using SimpleMedia.Data.Repository.Contracts;

namespace SimpleMedia.Data.Repository
{
    public class CommentRepository : BaseRepository<Comment>, ICommentRepository
    {
        public CommentRepository(SimpleMediaDbContext dbContext) : base(dbContext)
        {
        }
    }
}
