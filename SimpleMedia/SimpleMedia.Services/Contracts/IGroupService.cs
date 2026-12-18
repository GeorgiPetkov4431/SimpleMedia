using SimpleMedia.Services.DTOs.Group.Request;
using SimpleMedia.Services.DTOs.Group.Response;

namespace SimpleMedia.Services.Contracts
{
    public interface IGroupService
    {
        Task<IEnumerable<GetAllGroupsResponseModel>> GetAllGroupsAsync();

        Task CreateGroupAsync(GroupFormRequestData requestData);

        Task<GroupExtendedDataResponseModel?> GetGroupDetailsAsync(Guid id, string? userId);

        Task<GroupFormDataResponseModel?> GetGroupForEditingAsync(Guid id, string userId);

        Task EditGroupAsync(Guid groupId, GroupFormRequestData requestData);

        Task<GroupDeleteResponseModel?> GetGroupForDeletionAsync(Guid id, string userId);

        Task DeleteGroupAsync(Guid groupId);

        Task JoinGroupAsync(Guid groupId, string userId);

        Task LeaveGroupAsync(Guid groupId, string userId);

        Task<IEnumerable<GroupDropDownResponseModel>> GetJoinedGroupsAsync(string userId);

        Task<bool> CheckGroupExistsAsync(Guid groupId);

        Task<bool> IsUserOwnerOfGroupAsync(Guid groupId, string userId);

        Task DeleteAllGroupsByUserAsync(string userId);
    }
}
