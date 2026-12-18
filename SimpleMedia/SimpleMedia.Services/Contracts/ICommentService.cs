using SimpleMedia.Services.DTOs.Comment.Request;
using SimpleMedia.Services.DTOs.Comment.Response;

namespace SimpleMedia.Services.Contracts
{
    public interface ICommentService
    {
        Task<CommentFormDataResponseModel> GetCommentFormModelAsync(int postId);

        Task AddCommentAsync(CommentFormRequestData commentForm, string userId);

        Task DeleteAllCommentsByUserAsync(string userId);
    }
}
