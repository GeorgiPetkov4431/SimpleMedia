using Microsoft.AspNetCore.Mvc;
using SimpleMedia.Services.Contracts;
using SimpleMedia.Services.DTOs.Like.Response;
using SimpleMedia.Web.ViewModels.Like;

using static SimpleMedia.Common.ApplicationConstants;

namespace SimpleMedia.Controllers
{
    public class LikeController : BaseController
    {
        private readonly ILikeService _likeService;

        public LikeController(ILikeService likeService)
        {
            this._likeService = likeService;
        }

        [HttpGet]
        public async Task<IActionResult> All()
        {
            string userId = ValidateAuthorizedUserId(GetUserId());
            IEnumerable<GetAllLikesResponseModel> likedPostsResponse = await this._likeService
                .GetAllLikedPostsAsync(userId);

            IEnumerable<LikeAllViewModel> likedPosts = likedPostsResponse
                .Select(l => new LikeAllViewModel()
                {
                    PostId = l.PostId,
                    Title = l.Title,
                    UserName = l.UserName,
                    CreatedOn = l.CreatedOn.ToString(DateTimeFormat)
                })
                .ToArray();

            return View(likedPosts);
        }

        [HttpPost]
        public async Task<IActionResult> Unlike(int? id)
        {
            if (id == null || id <= 0)
            {
                return NotFound();
            }

            try
            {
                string userId = ValidateAuthorizedUserId(GetUserId());
                await this._likeService.LikePostAsync(id.Value, userId);

                return RedirectToAction(nameof(All));
            }
            catch (InvalidOperationException e)
            {
                TempData["Error"] = e.Message;

                return RedirectToAction("All", "Post");
            }
        }
    }
}
