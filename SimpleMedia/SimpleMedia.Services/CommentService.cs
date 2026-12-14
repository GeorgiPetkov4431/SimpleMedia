using Microsoft.EntityFrameworkCore;
using SimpleMedia.Data;
using SimpleMedia.Data.Models;
using SimpleMedia.Services.Contracts;
using SimpleMedia.Services.DTOs.Comment.Request;
using SimpleMedia.Services.DTOs.Comment.Response;

namespace SimpleMedia.Services
{
    public class CommentService : ICommentService
    {
        private readonly SimpleMediaDbContext _dbContext;

        public CommentService(SimpleMediaDbContext dbContext)
        {
            this._dbContext = dbContext;
        }

        public async Task<CommentFormDataResponseModel> GetCommentFormModelAsync(int postId)
        {
            Post? postExists = await this._dbContext.Posts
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

            await this._dbContext.Comments.AddAsync(comment);
            await this._dbContext.SaveChangesAsync();
        }
    }
}
