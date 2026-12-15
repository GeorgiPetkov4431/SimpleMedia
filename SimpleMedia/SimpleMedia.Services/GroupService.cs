using Microsoft.EntityFrameworkCore;
using SimpleMedia.Data.Repository.Contracts;
using SimpleMedia.Services.Contracts;
using SimpleMedia.Services.DTOs.Group.Response;

namespace SimpleMedia.Services
{
    public class GroupService : IGroupService
    {
        private readonly IGroupRepository _groupRepository;

        public GroupService(IGroupRepository groupRepository)
        {
            this._groupRepository = groupRepository;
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
    }
}
