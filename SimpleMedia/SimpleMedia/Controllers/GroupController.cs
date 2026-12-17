using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleMedia.Services.Contracts;
using SimpleMedia.Services.DTOs.Group.Request;
using SimpleMedia.Services.DTOs.Group.Response;
using SimpleMedia.Web.ViewModels.Group;
using SimpleMedia.Web.ViewModels.Post;
using static SimpleMedia.Common.ApplicationConstants;

namespace SimpleMedia.Controllers
{
    public class GroupController : BaseController
    {
        private readonly IGroupService _groupService;

        private readonly ILogger<GroupController> _logger;

        public GroupController(IGroupService groupService, ILogger<GroupController> logger)
        {
            this._groupService = groupService;
            this._logger = logger;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> All()
        {
            IEnumerable<GetAllGroupsResponseModel> allGroupsResponseData = await this._groupService
                .GetAllGroupsAsync();

            IEnumerable<GroupAllViewModel> allGroups = allGroupsResponseData
                .Select(g => new GroupAllViewModel()
                {
                    Id = g.Id,
                    Name = g.Name,
                    Description = g.Description,
                    MemberCount = g.MemberCount
                })
                .ToArray();

            return View(allGroups);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] GroupFormModel model)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError(string.Empty, "There was an error with your submission.");

                return View(model);
            }

            try
            {
                string userId = ValidateAuthorizedUserId(GetUserId());

                GroupFormRequestData groupFormRequestData = new GroupFormRequestData()
                {
                    Name = model.Name,
                    Description = model.Description,
                    CreatorUserId = userId
                };

                await this._groupService
                    .CreateGroupAsync(groupFormRequestData);

                TempData["Success"] = "Group created successfully!";
                return RedirectToAction(nameof(All));
            }
            catch (Exception e)
            {
                this._logger.LogCritical(e, "An error occurred while creating a new group.");

                return RedirectToAction(nameof(All));
            }
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            string? userId = GetUserId();

            GroupExtendedDataResponseModel? groupDetailsResponse = await this._groupService
                .GetGroupDetailsAsync(id.Value, userId);

            if (groupDetailsResponse == null)
            {
                return NotFound();
            }

            GroupDetailsViewModel groupDetailsViewModel = new GroupDetailsViewModel()
            {
                Id = groupDetailsResponse.Id,
                Name = groupDetailsResponse.Name,
                Description = groupDetailsResponse.Description,
                CreatedOn = groupDetailsResponse.CreatedOn.ToString(DateTimeFormat),
                MemberCount = groupDetailsResponse.MemberCount,
                IsMember = groupDetailsResponse.IsMember,
                OwnerUserName = groupDetailsResponse.OwnerUserName,
                Posts = groupDetailsResponse.Posts
                    .Select(p => new PostAllViewModel()
                    {
                        Id = p.Id,
                        Title = p.Title,
                        CreatedOn = p.CreatedOn.ToString(DateTimeFormat),
                        UserName = p.UserName,
                        LikesCount = p.LikesCount,
                        TagName = p.TagName
                    })
                    .ToArray()
            };

            return View(groupDetailsViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] Guid? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            try
            {
                string userId = ValidateAuthorizedUserId(GetUserId());
                GroupFormDataResponseModel? groupFormData = await this._groupService
                    .GetGroupForEditingAsync(id.Value, userId);

                if (groupFormData == null)
                {
                    return NotFound();
                }

                GroupFormModel groupFormModel = new GroupFormModel()
                {
                    Name = groupFormData.Name,
                    Description = groupFormData.Description
                };

                return View(groupFormModel);
            }
            catch (UnauthorizedAccessException e)
            {
                TempData["Error"] = e.Message;

                return RedirectToAction(nameof(All));
            }
            catch (Exception e)
            {
                this._logger.LogCritical(e, "An error occurred while retrieving the post for editing with ID {GroupId}.", id.Value);

                this.TempData["Error"] = e.Message;
                return RedirectToAction(nameof(All));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] Guid? id, [FromForm] GroupFormModel model)
        {
            if (id == null)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                ModelState.AddModelError(string.Empty, "There was an error with your submission.");

                return View(model);
            }

            string userId = ValidateAuthorizedUserId(GetUserId());
            bool isOwner = await this._groupService
                .IsUserOwnerOfGroupAsync(id.Value, userId);

            if (!isOwner)
            {
                TempData["Error"] = "You cannot edit a group that you do not own!";

                return RedirectToAction(nameof(All));
            }

            try
            {
                GroupFormRequestData requestData = new GroupFormRequestData()
                {
                    Name = model.Name,
                    Description = model.Description
                };

                await this._groupService
                    .EditGroupAsync(id.Value, requestData);

                TempData["Success"] = "Group edited successfully!";
            }
            catch (InvalidOperationException e)
            {
                TempData["Error"] = e.Message;
            }

            return RedirectToAction(nameof(All));
        }

        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute] Guid? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            try
            {
                string userId = ValidateAuthorizedUserId(GetUserId());
                GroupDeleteResponseModel? groupDeleteData = await this._groupService
                    .GetGroupForDeletionAsync(id.Value, userId);

                if (groupDeleteData == null)
                {
                    return NotFound();
                }

                GroupDeleteViewModel groupDeleteModel = new GroupDeleteViewModel()
                {
                    Id = groupDeleteData.Id,
                    Name = groupDeleteData.Name,
                    CreatedOn = groupDeleteData.CreatedOn.ToString(DateTimeFormat)
                };

                return View(groupDeleteModel);
            }
            catch (UnauthorizedAccessException e)
            {
                TempData["Error"] = e.Message;

                return RedirectToAction(nameof(All));
            }
            catch (Exception e)
            {
                this._logger.LogCritical(e, "An error occurred while retrieving the post for deletion with ID {GroupId}.", id.Value);

                this.TempData["Error"] = e.Message;
                return RedirectToAction(nameof(All));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromRoute] Guid? id, GroupDeleteViewModel model)
        {
            if (id == null)
            {
                return BadRequest();
            }
            
            if (id.Value != model.Id)
            {
                return BadRequest("There was an error with your request, try again!");
            }

            string userId = ValidateAuthorizedUserId(GetUserId());
            bool isOwner = await this._groupService
                .IsUserOwnerOfGroupAsync(id.Value, userId);

            if (!isOwner)
            {
                TempData["Error"] = "You cannot delete a group that you do not own!";

                return RedirectToAction(nameof(All));
            }

            try
            {
                await this._groupService
                    .DeleteGroupAsync(id.Value);

                TempData["Success"] = "Group deleted successfully!";
                return RedirectToAction(nameof(All));
            }
            catch (InvalidOperationException e)
            {
                this._logger.LogCritical(e, "An error occurred while deleting the group with ID {GroupId}.", id.Value);
                TempData["Error"] = e.Message;

                return RedirectToAction(nameof(All));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Join([FromRoute] Guid? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            try
            {
                string userId = ValidateAuthorizedUserId(GetUserId());
                await this._groupService
                    .JoinGroupAsync(id.Value, userId);

                return RedirectToAction(nameof(Details), new { id });
            }
            catch (InvalidOperationException e)
            {
                TempData["Error"] = e.Message;

                return RedirectToAction(nameof(All));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Leave([FromRoute] Guid? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            try
            {
                string userId = ValidateAuthorizedUserId(GetUserId());
                await this._groupService
                    .LeaveGroupAsync(id.Value, userId);

                bool groupExists = await this._groupService
                    .CheckGroupExistsAsync(id.Value);

                if (!groupExists)
                {
                    return RedirectToAction(nameof(All));
                }
                else
                {
                    return RedirectToAction(nameof(Details), new { id });
                }
            }
            catch (InvalidOperationException e)
            {
                TempData["Error"] = e.Message;

                return RedirectToAction(nameof(All));
            }
        }
    }
}
