using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleMedia.Services.Contracts;
using SimpleMedia.Services.DTOs.Group.Response;
using SimpleMedia.Services.DTOs.Post.Request;
using SimpleMedia.Services.DTOs.Post.Response;
using SimpleMedia.Services.DTOs.Tag.Response;
using SimpleMedia.Web.ViewModels.Comment;
using SimpleMedia.Web.ViewModels.Group;
using SimpleMedia.Web.ViewModels.Post;
using SimpleMedia.Web.ViewModels.Tag;
using static SimpleMedia.Common.ApplicationConstants;

namespace SimpleMedia.Controllers
{
    public class PostController : BaseController
    {
        private readonly ILogger<PostController> _logger;

        private readonly IPostService _postService;
        private readonly ILikeService _likeService;
        private readonly ITagService _tagService;
        private readonly IGroupService _groupService;

        public PostController(ILogger<PostController> logger,
            IPostService postService,
            ILikeService likeService,
            ITagService tagService,
            IGroupService groupService)
        {
            this._logger = logger;
            this._postService = postService;
            this._likeService = likeService;
            this._tagService = tagService;
            this._groupService = groupService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> All(string? keyword, int? tagId)
        {
            IEnumerable<GetAllPostsResponseModel> allPostsResponse = await this._postService
                .GetAllPostsAsync(keyword, tagId);

            IEnumerable<PostAllViewModel> allPosts = allPostsResponse
                .Select(p => new PostAllViewModel()
                {
                    Id = p.Id,
                    Title = p.Title,
                    UserName = p.UserName,
                    CreatedOn = p.CreatedOn.ToString(DateTimeFormat),
                    LikesCount = p.LikesCount,
                    TagName = p.TagName
                })
                .ToArray();

            ViewData["AllTags"] = await GetTagsAsync();
            ViewData["SelectedTagId"] = tagId;

            return View(allPosts);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {

            PostFormModel postFormModel = new PostFormModel()
            {
                Tags = await GetTagsAsync(),
                JoinedGroups = await GetJoinedGroupsAsync()
            };

            return View(postFormModel);
        }

        [HttpPost]
        public async Task<IActionResult> Create(PostFormModel model)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError(string.Empty, "There was an error with your submission.");

                model.Tags = await GetTagsAsync();
                model.JoinedGroups = await GetJoinedGroupsAsync();
                return View(model);
            }

            bool isTagValid = await this._tagService
                .CheckTagExists(model.TagId);

            if (!isTagValid)
            {
                ModelState.AddModelError(nameof(PostFormModel.TagId), "The selected tag does not exist.");

                model.Tags = await GetTagsAsync();
                model.JoinedGroups = await GetJoinedGroupsAsync();
                return View(model);
            }

            if (model.GroupId != null)
            {
                bool isGroupValid = await this._groupService
                    .CheckGroupExistsAsync(model.GroupId.Value);

                if (!isGroupValid)
                {
                    ModelState.AddModelError(nameof(PostFormModel.GroupId.Value), "The selected Group does not exist.");

                    model.JoinedGroups = await GetJoinedGroupsAsync();
                    model.Tags = await GetTagsAsync();
                    return View(model);
                }
            }

            try
            {
                string userId = ValidateAuthorizedUserId(GetUserId());

                PostFormRequestData requestData = new PostFormRequestData()
                {
                    Title = model.Title,
                    Content = model.Content,
                    TagId = model.TagId,
                    GroupId = model.GroupId
                };

                await this._postService.CreatePostAsync(requestData, userId);

                TempData["Success"] = "Post created successfully!";
                return RedirectToAction(nameof(All));
            }
            catch (InvalidOperationException e)
            {
                this._logger.LogCritical(e, "An error occurred while creating a new post.");

                return RedirectToAction(nameof(All));
            }
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Details([FromRoute] int? id)
        {
            if (id == null || id <= 0)
            {
                return BadRequest();
            }

            string? userId = GetUserId();
            PostExtendedDataResponseModel? postDetailsResponse = await this._postService
                .GetPostDetailsAsync(id.Value, userId);

            if (postDetailsResponse == null)
            {
                return NotFound();
            }

            PostDetailsViewModel postDetails = new PostDetailsViewModel()
            {
                Id = postDetailsResponse.Id,
                Title = postDetailsResponse.Title,
                Content = postDetailsResponse.Content,
                UserName = postDetailsResponse.UserName,
                CreatedOn = postDetailsResponse.CreatedOn.ToString(DateTimeFormat),
                TagName = postDetailsResponse.TagName,
                LikesCount = postDetailsResponse.LikesCount,
                LikedByCurrentUser = postDetailsResponse.LikedByCurrentUser,
                Comments = postDetailsResponse.Comments
                    .Select(c => new CommentAllViewModel()
                    {
                        Content = c.Content,
                        UserName = c.UserName,
                        CreatedOn = c.CreatedOn.ToString(DateTimeFormat)
                    })
                    .ToArray()
            };

            return View(postDetails);
        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int? id)
        {
            if (id == null || id <= 0)
            {
                return BadRequest();
            }

            try
            {
                string userId = ValidateAuthorizedUserId(GetUserId());
                PostFormDataResponseModel? postForEditingModel = await this._postService
                    .GetPostForEditingAsync(id.Value, userId);

                if (postForEditingModel == null)
                {
                    return NotFound();
                }

                PostFormModel postForEditing = new PostFormModel()
                {
                    Title = postForEditingModel.Title,
                    Content = postForEditingModel.Content,
                    TagId = postForEditingModel.TagId,
                    Tags = postForEditingModel.Tags
                        .Select(t => new TagDropDownViewModel()
                        {
                            Id = t.Id,
                            Name = t.Name
                        })
                        .ToArray()
                };

                return View(postForEditing);
            }
            catch (UnauthorizedAccessException e)
            {
                TempData["Error"] = e.Message;

                return RedirectToAction(nameof(All));
            }
            catch (InvalidOperationException e)
            {
                this._logger.LogCritical(e, "An error occurred while retrieving the post for editing with ID {PostId}.", id.Value);
                
                this.TempData["Error"] = e.Message;
                return RedirectToAction(nameof(All));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int? id, PostFormModel model)
        {
            if (id == null || id <= 0)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                ModelState.AddModelError(string.Empty, "There was an error with your submission.");

                model.Tags = await GetTagsAsync();
                return View(model);
            }

            bool isTagValid = await this._tagService
                .CheckTagExists(model.TagId);
            if (!isTagValid)
            {
                ModelState.AddModelError(nameof(PostFormModel.TagId), "The selected tag does not exist.");

                model.Tags = await GetTagsAsync();
                return View(model);
            }

            string userId = ValidateAuthorizedUserId(GetUserId());
            bool isUserPostAuthor = await this._postService
                .IsUserAuthorOfPostAsync(id.Value, userId);

            if (!isUserPostAuthor)
            {
                TempData["Error"] = "You are not authorized to edit this post.";
                return RedirectToAction(nameof(All));
            }

            try
            {
                PostFormRequestData requestData = new PostFormRequestData()
                {
                    Title = model.Title,
                    Content = model.Content,
                    TagId = model.TagId
                };

                await this._postService
                    .EditPostAsync(id.Value, requestData);

                TempData["Success"] = "Post edited successfully!";
            }
            catch (InvalidOperationException e)
            {
                TempData["Error"] = e.Message;
            }

            return RedirectToAction(nameof(All));
        }

        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute] int? id)
        {
            if (id == null || id <= 0)
            {
                return BadRequest();
            }

            try
            {
                string userId = ValidateAuthorizedUserId(GetUserId());
                PostDeleteResponseModel? postDeleteResponse = await this._postService
                    .GetPostForDeletionAsync(id.Value, userId);

                if (postDeleteResponse == null)
                {
                    return NotFound();
                }

                PostDeleteViewModel postForDeletion = new PostDeleteViewModel()
                {
                    Id = postDeleteResponse.Id,
                    Title = postDeleteResponse.Title,
                    UserName = postDeleteResponse.UserName,
                    CreatedOn = postDeleteResponse.CreatedOn.ToString(DateTimeFormat)
                };

                return View(postForDeletion);
            }
            catch (UnauthorizedAccessException e)
            {
                TempData["Error"] = e.Message;

                return RedirectToAction(nameof(All));
            }
            catch (InvalidOperationException e)
            {
                this._logger.LogCritical(e, "An error occurred while retrieving the post for deletion with ID {PostId}.", id.Value);
                
                this.TempData["Error"] = e.Message;
                return RedirectToAction(nameof(All));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromRoute] int? id, PostDeleteViewModel model)
        {
            if (id == null || id <= 0)
            {
                return BadRequest();
            }

            if (id.Value != model.Id)
            {
                return BadRequest("There was an error with your request, try again!");
            }

            string userId = ValidateAuthorizedUserId(GetUserId());
            bool isUserPostAuthor = await this._postService
                .IsUserAuthorOfPostAsync(id.Value, userId);

            if (!isUserPostAuthor)
            {
                TempData["Error"] = "You are not authorized to delete this post.";
                return RedirectToAction(nameof(All));
            }

            try
            {
                await this._postService
                    .DeletePostAsync(id.Value);

                TempData["Success"] = "Post deleted successfully!";
                return RedirectToAction(nameof(All));
            }
            catch (InvalidOperationException e)
            {
                this._logger.LogCritical(e, "An error occurred while deleting the post with ID {PostId}.", id.Value);
                TempData["Error"] = e.Message;

                return RedirectToAction(nameof(All));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Like([FromRoute] int? id)
        {
            if (id == null || id <= 0)
            {
                return BadRequest();
            }

            try
            {
                string userId = ValidateAuthorizedUserId(GetUserId());
                await this._likeService.LikePostAsync(id.Value, userId);

                return RedirectToAction(nameof(Details), new { id });
            }
            catch (InvalidOperationException e)
            {
                TempData["Error"] = e.Message;

                return RedirectToAction(nameof(All));
            }
        }

        private async Task<IEnumerable<TagDropDownViewModel>> GetTagsAsync()
        {
            IEnumerable<TagDropDownResponseModel> tagsResponse = await this._tagService
                .LoadTagsDropDownViewAsync();

            IEnumerable<TagDropDownViewModel> tags = tagsResponse
                .Select(t => new TagDropDownViewModel()
                {
                    Id = t.Id,
                    Name = t.Name
                })
                .ToArray();

            return tags;
        }

        private async Task<IEnumerable<GroupDropDownViewModel>> GetJoinedGroupsAsync()
        {
            string userId = ValidateAuthorizedUserId(GetUserId());

            IEnumerable<GroupDropDownResponseModel> joinedGroupsResponse = await this._groupService
                .GetJoinedGroupsAsync(userId);

            IEnumerable<GroupDropDownViewModel> joinedGroups = joinedGroupsResponse
                .Select(g => new GroupDropDownViewModel()
                {
                    Id = g.Id,
                    Name = g.Name
                })
                .ToArray();

            return joinedGroups;
        }
    }
}
