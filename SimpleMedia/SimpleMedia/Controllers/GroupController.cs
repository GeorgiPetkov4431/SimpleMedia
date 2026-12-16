using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleMedia.Services.Contracts;
using SimpleMedia.Services.DTOs.Group.Request;
using SimpleMedia.Services.DTOs.Group.Response;
using SimpleMedia.Web.ViewModels.Group;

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
                this._logger.LogCritical(e, "An error occurred while creating a new post.");

                return RedirectToAction(nameof(All));
            }
        }
    }
}
