using SimpleMedia.Services.DTOs.Group.Request;
using SimpleMedia.Services.DTOs.Group.Response;

namespace SimpleMedia.Services.Contracts
{
    public interface IGroupService
    {
        Task<IEnumerable<GetAllGroupsResponseModel>> GetAllGroupsAsync();

        Task CreateGroupAsync(GroupFormRequestData requestData);
    }
}
