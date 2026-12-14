using Microsoft.EntityFrameworkCore;
using SimpleMedia.Data;
using SimpleMedia.Services.Contracts;
using SimpleMedia.Services.DTOs.Tag.Response;

namespace SimpleMedia.Services
{
    public class TagService : ITagService
    {
        private readonly SimpleMediaDbContext _dbContext;

        public TagService(SimpleMediaDbContext dbContext)
        {
            this._dbContext = dbContext;
        }

        public async Task<IEnumerable<TagDropDownResponseModel>> LoadTagsDropDownViewAsync()
        {
            IEnumerable<TagDropDownResponseModel> tagsDropDownView = await this._dbContext.Tags
                .OrderBy(t => t.Id)
                .Select(t => new TagDropDownResponseModel()
                {
                    Id = t.Id,
                    Name = t.Name
                })
                .ToArrayAsync();

            return tagsDropDownView;
        }

        public async Task<bool> CheckTagExists(int tagId)
        {
            return await this._dbContext.Tags
                .AnyAsync(t => t.Id == tagId);
        }
    }
}
