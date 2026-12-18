using SimpleMedia.Services.DTOs.Post.Request;
using SimpleMedia.Services.DTOs.Post.Response;

namespace SimpleMedia.Services.Contracts
{
    public interface IPostService
    {
        Task<IEnumerable<GetAllPostsResponseModel>> GetAllPostsAsync(string? keyword, int? tagId);

        Task<IEnumerable<GetAllPostsResponseModel>?> GetTopPostsAsync();

        Task CreatePostAsync(PostFormRequestData requestData, string userId);

        Task<PostExtendedDataResponseModel?> GetPostDetailsAsync(int postId, string? userId);

        Task<PostFormDataResponseModel?> GetPostForEditingAsync(int postId, string userId);

        Task EditPostAsync(int postId, PostFormRequestData requestData);

        Task<PostDeleteResponseModel?> GetPostForDeletionAsync(int postId, string userId);

        Task DeletePostAsync(int postId);

        Task<bool> IsUserAuthorOfPostAsync(int postId, string userId);

        Task DeleteAllPostsByUserAsync(string userId);
    }
}
