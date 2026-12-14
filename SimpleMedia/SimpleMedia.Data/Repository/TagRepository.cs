using SimpleMedia.Data.Models;
using SimpleMedia.Data.Repository.Common;
using SimpleMedia.Data.Repository.Contracts;

namespace SimpleMedia.Data.Repository
{
    public class TagRepository : BaseRepository<Tag>, ITagRepository
    {
        public TagRepository(SimpleMediaDbContext dbContext) : base(dbContext)
        {
        }
    }
}
