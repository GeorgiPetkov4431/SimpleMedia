using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleMedia.Services.Contracts;
using SimpleMedia.Services.DTOs.Group.Response;
using SimpleMedia.Web.ViewModels.Group;

namespace SimpleMedia.Controllers
{
    public class GroupController : BaseController
    {
        private readonly IGroupService _groupService;

        public GroupController(IGroupService groupService)
        {
            this._groupService = groupService;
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
    }
}
