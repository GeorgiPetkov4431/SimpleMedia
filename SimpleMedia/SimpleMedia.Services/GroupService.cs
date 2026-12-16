using Microsoft.EntityFrameworkCore;
using SimpleMedia.Data.Models;
using SimpleMedia.Data.Repository.Contracts;
using SimpleMedia.Services.Contracts;
using SimpleMedia.Services.DTOs.Group.Request;
using SimpleMedia.Services.DTOs.Group.Response;

namespace SimpleMedia.Services
{
    public class GroupService : IGroupService
    {
        private readonly IGroupRepository _groupRepository;
        private readonly IUserGroupRepository _userGroupRepository;

        public GroupService(IGroupRepository groupRepository, IUserGroupRepository userGroupRepository)
        {
            this._groupRepository = groupRepository;
            this._userGroupRepository = userGroupRepository;
        }

        public async Task<IEnumerable<GetAllGroupsResponseModel>> GetAllGroupsAsync()
        {
            IEnumerable<GetAllGroupsResponseModel> allGroupsResponseModel = await this._groupRepository
                .AllAsNoTracking()
                .OrderBy(g => g.Members.Count())
                .ThenBy(g => g.Name)
                .ThenByDescending(g => g.CreatedOn)
                .Select(g => new GetAllGroupsResponseModel()
                {
                    Id = g.Id,
                    Name = g.Name,
                    Description = g.Description,
                    MemberCount = g.Members.Count()
                })
                .ToArrayAsync();

            return allGroupsResponseModel;
        }

        public async Task CreateGroupAsync(GroupFormRequestData requestData)
        {
            Group group = new Group()
            {
                Name = requestData.Name,
                Description = requestData.Description,
                CreatedOn = DateTime.UtcNow,
                GroupOwnerId = requestData.CreatorUserId
            };

            await this._groupRepository.AddAsync(group);

            UserGroup userGroup = new UserGroup()
            {
                GroupId = group.Id,
                UserId = requestData.CreatorUserId,
                JoinedOn = DateTime.UtcNow
            };

            await this._userGroupRepository.AddAsync(userGroup);

            await this._groupRepository.SaveChangesAsync();
            await this._userGroupRepository.SaveChangesAsync();
        }
    }
}
