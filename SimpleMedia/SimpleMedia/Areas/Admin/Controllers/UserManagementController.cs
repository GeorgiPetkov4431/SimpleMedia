using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleMedia.Areas.Admin.ViewModels;
using SimpleMedia.Services.Contracts;
using static SimpleMedia.Common.ApplicationConstants;

namespace SimpleMedia.Areas.Admin.Controllers
{
    public class UserManagementController : BaseAdminController
    {
        private readonly UserManager<IdentityUser> _userManager;

        private readonly ICommentService _commentService;
        private readonly IGroupService _groupService;
        private readonly ILikeService _likeService;
        private readonly IPostService _postService;

        public UserManagementController(UserManager<IdentityUser> userManager,
            ICommentService commentService,
            IGroupService groupService,
            ILikeService likeService,
            IPostService postService)
        {
            this._userManager = userManager;
            this._commentService = commentService;
            this._groupService = groupService;
            this._likeService = likeService;
            this._postService = postService;
        }

        [HttpGet]
        public async Task<IActionResult> Manage()
        {
            IEnumerable<UserManagementViewModel> usersViewModel = await this._userManager.Users
                .AsSplitQuery()
                .Select(u => new UserManagementViewModel()
                {
                    Id = u.Id,
                    UserName = u.UserName!,
                    Email = u.Email!
                })
                .ToArrayAsync();

            foreach (UserManagementViewModel userViewModel in usersViewModel)
            {
                IdentityUser user = (await this._userManager
                    .FindByIdAsync(userViewModel.Id))!;

                userViewModel.Roles = await this._userManager
                    .GetRolesAsync(user);
            }

            return View(usersViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> AddAdmin(string? userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return BadRequest();
            }

            IdentityUser? user = await this._userManager
                .FindByIdAsync(userId);

            if (user == null)
            {
                TempData["Error"] = "User not found!";

                return RedirectToAction(nameof(Manage));
            }

            IdentityResult result = await this._userManager.AddToRoleAsync(user, AdminRoleName);
            if (!result.Succeeded)
            {
                TempData["Error"] = "Failed to add user to Admin role!";

                return RedirectToAction(nameof(Manage));
            }

            TempData["Success"] = "User promoted to Admin successfully!";

            return RedirectToAction(nameof(Manage));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser([FromForm] string? userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return BadRequest();
            }

            IdentityUser? user = await this._userManager
                .FindByIdAsync(userId);
            if (user == null)
            {
                TempData["Error"] = "User not found!";

                return RedirectToAction(nameof(Manage));
            }

            await this._commentService.DeleteAllCommentsByUserAsync(userId);
            await this._likeService.DeleteAllLikesByUserAsync(userId);
            await this._postService.DeleteAllPostsByUserAsync(userId);
            await this._groupService.DeleteAllGroupsByUserAsync(userId);

            IdentityResult result = await this._userManager
                .DeleteAsync(user);
            if (!result.Succeeded)
            {
                TempData["Error"] = "Failed to delete user! Please try again later!";

                return RedirectToAction(nameof(Manage));
            }

            TempData["Success"] = "User deleted successfully";

            return RedirectToAction(nameof(Manage));
        }
    }
}
