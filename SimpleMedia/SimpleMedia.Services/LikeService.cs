using Microsoft.EntityFrameworkCore;
using SimpleMedia.Data.Models;
using SimpleMedia.Data.Repository.Contracts;
using SimpleMedia.Services.Contracts;
using SimpleMedia.Services.DTOs.Like.Response;

namespace SimpleMedia.Services
{
    public class LikeService : ILikeService
    {
        private readonly ILikeRepository _likeRepository;
        private readonly IPostRepository _postRepository;

        public LikeService(ILikeRepository likeRepository, IPostRepository postRepository)
        {
            this._likeRepository = likeRepository;
            this._postRepository = postRepository;
        }

        public async Task<IEnumerable<GetAllLikesResponseModel>> GetAllLikedPostsAsync(string userId)
        {
            IEnumerable<GetAllLikesResponseModel> likedPosts = await this._likeRepository
                .AllAsNoTracking()
                //.Include(pl => pl.Post)
                .OrderByDescending(pl => pl.LikedOn)
                .Where(pl => pl.UserId == userId)
                .Select(pl => new GetAllLikesResponseModel()
                {
                    PostId = pl.Post.Id,
                    Title = pl.Post.Title,
                    UserName = pl.User.UserName!,
                    CreatedOn = pl.Post.CreatedOn
                })
                .ToArrayAsync();

            return likedPosts;
        }

        public async Task LikePostAsync(int postId, string userId)
        {
            bool postExists = await this._postRepository
                .AllAsNoTracking()
                .AnyAsync(p => p.Id == postId);

            if (!postExists)
            {
                throw new InvalidOperationException("Post not found!");
            }

            PostLike? alreadyLiked = await this._likeRepository
                .AllAsNoTracking()
                .FirstOrDefaultAsync(pl => pl.UserId == userId && pl.PostId == postId);

            if (alreadyLiked == null)
            {
                PostLike postLike = new PostLike()
                {
                    UserId = userId,
                    PostId = postId,
                    LikedOn = DateTime.UtcNow
                };

                await this._likeRepository.AddAsync(postLike);
            }
            else
            {
                this._likeRepository.Remove(alreadyLiked);
            }

            await this._likeRepository.SaveChangesAsync();
        }

        public async Task DeleteAllLikesByUserAsync(string userId)
        {
            IEnumerable<PostLike> likesToDelete = await this._likeRepository
                .AllAsNoTracking()
                .Where(pl => pl.UserId == userId)
                .ToArrayAsync();

            this._likeRepository.RemoveRange(likesToDelete);
            await this._likeRepository.SaveChangesAsync();
        }
    }
}
