using Microsoft.EntityFrameworkCore;
using SimpleMedia.Data.Repository.Contracts;
using SimpleMedia.Services.Contracts;
using SimpleMedia.Services.DTOs.Tag.Response;

namespace SimpleMedia.Services
{
    public class TagService : ITagService
    {
        private readonly ITagRepository _tagRepository;

        public TagService(ITagRepository tagRepository)
        {
            this._tagRepository = tagRepository;
        }

        public async Task<IEnumerable<TagDropDownResponseModel>> LoadTagsDropDownViewAsync()
        {
            IEnumerable<TagDropDownResponseModel> tagsDropDownView = await this._tagRepository
                .AllAsNoTracking()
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
            return await this._tagRepository
                .AllAsNoTracking()
                .AnyAsync(t => t.Id == tagId);
        }
    }
}
