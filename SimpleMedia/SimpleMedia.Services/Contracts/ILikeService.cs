using SimpleMedia.Services.DTOs.Like.Response;

namespace SimpleMedia.Services.Contracts
{
    public interface ILikeService
    {
        Task<IEnumerable<GetAllLikesResponseModel>> GetAllLikedPostsAsync(string userId);

        Task LikePostAsync(int postId, string userId);

        Task DeleteAllLikesByUserAsync(string userId);
    }
}
