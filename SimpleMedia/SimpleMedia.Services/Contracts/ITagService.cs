using SimpleMedia.Services.DTOs.Tag.Response;

namespace SimpleMedia.Services.Contracts
{
    public interface ITagService
    {
        Task<IEnumerable<TagDropDownResponseModel>> LoadTagsDropDownViewAsync();

        Task<bool> CheckTagExists(int tagId);
    }
}
