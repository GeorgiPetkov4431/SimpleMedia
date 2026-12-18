using Microsoft.EntityFrameworkCore;
using SimpleMedia.Data.Models;
using SimpleMedia.Data.Repository.Contracts;
using SimpleMedia.Services.Contracts;
using SimpleMedia.Services.DTOs.Comment.Request;
using SimpleMedia.Services.DTOs.Comment.Response;

namespace SimpleMedia.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IPostRepository _postRepository;

        public CommentService(ICommentRepository commentRepository, IPostRepository postRepository)
        {
            this._commentRepository = commentRepository;
            this._postRepository = postRepository;
        }

        public async Task<CommentFormDataResponseModel> GetCommentFormModelAsync(int postId)
        {
            Post? postExists = await this._postRepository
                .AllAsNoTracking()
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == postId);

            if (postExists == null)
            {
                throw new InvalidOperationException("This post does not exist!");
            }

            CommentFormDataResponseModel commentFormResponseData = new CommentFormDataResponseModel()
            {
                PostId = postExists.Id,
                PostAuthorUserName = postExists.User.UserName!
            };

            return commentFormResponseData;
        }

        public async Task AddCommentAsync(CommentFormRequestData commentForm, string userId)
        {
            Comment comment = new Comment()
            {
                Content = commentForm.Content,
                CreatedOn = DateTime.UtcNow,
                UserId = userId,
                PostId = commentForm.PostId
            };

            await this._commentRepository.AddAsync(comment);
            await this._commentRepository.SaveChangesAsync();
        }

        public async Task DeleteAllCommentsByUserAsync(string userId)
        {
            IEnumerable<Comment> commentsToDelete = await this._commentRepository
                .AllAsNoTracking()
                .Where(c => c.UserId == userId)
                .ToArrayAsync();

            this._commentRepository.RemoveRange(commentsToDelete);
            await this._commentRepository.SaveChangesAsync();
        }
    }
}
