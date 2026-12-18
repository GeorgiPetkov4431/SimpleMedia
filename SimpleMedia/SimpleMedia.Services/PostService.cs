using Microsoft.EntityFrameworkCore;
using SimpleMedia.Data.Models;
using SimpleMedia.Data.Repository.Contracts;
using SimpleMedia.Services.Contracts;
using SimpleMedia.Services.DTOs.Comment.Response;
using SimpleMedia.Services.DTOs.Post.Request;
using SimpleMedia.Services.DTOs.Post.Response;
using static SimpleMedia.Common.ApplicationConstants;

namespace SimpleMedia.Services
{
    public class PostService : IPostService
    {
        private readonly IPostRepository _postRepository;

        private readonly ITagService _tagService;

        public PostService(IPostRepository postRepository, ITagService tagService)
        {
            this._postRepository = postRepository;
            this._tagService = tagService;
        }

        public async Task<IEnumerable<GetAllPostsResponseModel>> GetAllPostsAsync(string? keyword, int? tagId)
        {
            IQueryable<Post> query = this._postRepository
                .AllAsNoTracking()
                .OrderByDescending(p => p.CreatedOn)
                .ThenBy(p => p.Title)
                .ThenBy(p => p.User.UserName);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query
                    .Where(e => EF.Functions.Like(e.Title, $"%{keyword}%"));
            }

            if (tagId.HasValue && tagId.Value > 0)
            {
                query = query
                    .Where(p => p.TagId == tagId.Value);
            }

            IEnumerable<GetAllPostsResponseModel> allPosts = await query
                .Select(p => new GetAllPostsResponseModel()
                {
                    Id = p.Id,
                    Title = p.Title,
                    UserName = p.User.UserName!,
                    CreatedOn = p.CreatedOn,
                    TagName = p.Tag.Name,
                    LikesCount = p.PostLikes.Count
                })
                .ToArrayAsync();

            return allPosts;
        }

        public async Task<IEnumerable<GetAllPostsResponseModel>?> GetTopPostsAsync()
        {
            IEnumerable<GetAllPostsResponseModel> topPosts = await this._postRepository
                .AllAsNoTracking()
                .OrderByDescending(p => p.PostLikes.Count)
                .ThenByDescending(p => p.CreatedOn)
                .Where(p => p.CreatedOn >= DateTime.UtcNow.AddDays(-7) && p.PostLikes.Count > 0)
                .Take(TopPostCount)
                .Select(p => new GetAllPostsResponseModel()
                {
                    Id = p.Id,
                    Title = p.Title,
                    UserName = p.User.UserName!,
                    CreatedOn = p.CreatedOn,
                    TagName = p.Tag.Name,
                    LikesCount = p.PostLikes.Count
                })
                .ToArrayAsync();

            return topPosts;
        }

        public async Task CreatePostAsync(PostFormRequestData requestData, string userId)
        {
            Post postToCreate = new Post()
            {
                Title = requestData.Title,
                Content = requestData.Content,
                CreatedOn = DateTime.UtcNow,
                TagId = requestData.TagId,
                UserId = userId,
                GroupId = requestData.GroupId
            };

            await this._postRepository.AddAsync(postToCreate);
            await this._postRepository.SaveChangesAsync();
        }

        public async Task<PostExtendedDataResponseModel?> GetPostDetailsAsync(int postId, string? userId)
        {
            Post? post = await this._postRepository
                .AllAsNoTracking()
                .Include(p => p.User)
                .Include(p => p.PostLikes)
                .Include(p => p.Tag)
                .Include(p => p.Comments)
                .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(p => p.Id == postId);

            if (post == null)
            {
                return null;
            }

            PostExtendedDataResponseModel postDetails = new PostExtendedDataResponseModel()
            {
                Id = post.Id,
                Title = post.Title,
                Content = post.Content,
                UserName = post.User.UserName!,
                CreatedOn = post.CreatedOn,
                LikesCount = post.PostLikes.Count,
                TagName = post.Tag.Name,
                LikedByCurrentUser = userId != null && post.PostLikes.Any(pl => pl.UserId == userId),
                Comments = post.Comments
                    .OrderBy(c => c.CreatedOn)
                    .Select(c => new GetAllCommentsResponseModel()
                    {
                        UserName = c.User.UserName!,
                        Content = c.Content,
                        CreatedOn = c.CreatedOn
                    })
                    .ToArray()
            };

            return postDetails;
        }

        public async Task<PostFormDataResponseModel?> GetPostForEditingAsync(int postId, string userId)
        {
            Post? post = await this._postRepository
                .AllAsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == postId);

            if (post == null)
            {
                return null;
            }

            if (post.UserId != userId)
            {
                throw new UnauthorizedAccessException("You cannot edit a post that isn't your own!");
            }

            PostFormDataResponseModel postToEditForm = new PostFormDataResponseModel()
            {
                Title = post.Title,
                Content = post.Content,
                TagId = post.TagId,
                Tags = await this._tagService
                    .LoadTagsDropDownViewAsync()
            };

            return postToEditForm;
        }

        public async Task EditPostAsync(int postId, PostFormRequestData requestData)
        {
            Post? post = await this._postRepository
                .AllAsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == postId);

            if (post == null)
            {
                throw new InvalidOperationException("Post not found.");
            }

            post.Title = requestData.Title;
            post.Content = requestData.Content;
            post.TagId = requestData.TagId;

            this._postRepository.Update(post);
            await this._postRepository.SaveChangesAsync();
        }

        public async Task<PostDeleteResponseModel?> GetPostForDeletionAsync(int postId, string userId)
        {
            Post? post = await this._postRepository
                .AllAsNoTracking()
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == postId);

            if (post == null)
            {
                return null;
            }

            if (post.UserId != userId)
            {
                throw new UnauthorizedAccessException("You cannot delete a post that isn't your own!");
            }

            PostDeleteResponseModel postToDelete = new PostDeleteResponseModel()
            {
                Id = post.Id,
                Title = post.Title,
                UserName = post.User.UserName!,
                CreatedOn = post.CreatedOn
            };

            return postToDelete;
        }

        public async Task DeletePostAsync(int id)
        {
            Post? post = await this._postRepository
                .AllAsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (post == null)
            {
                throw new InvalidOperationException("Post not found!");
            }

            this._postRepository.Remove(post);
            await this._postRepository.SaveChangesAsync();
        }

        public async Task<bool> IsUserAuthorOfPostAsync(int postId, string userId)
        {
            bool isAuthor = await this._postRepository
                .AllAsNoTracking()
                .AnyAsync(p => p.Id == postId && p.UserId == userId);

            return isAuthor;
        }

        public async Task DeleteAllPostsByUserAsync(string userId)
        {
            IEnumerable<Post> postsToDelete = await this._postRepository
                .AllAsNoTracking()
                .Where(p => p.UserId == userId)
                .ToArrayAsync();

            this._postRepository.RemoveRange(postsToDelete);
            await this._postRepository.SaveChangesAsync();
        }
    }
}
