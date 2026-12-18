using Microsoft.EntityFrameworkCore;
using SimpleMedia.Data.Models;
using SimpleMedia.Data.Repository.Contracts;
using SimpleMedia.Services.Contracts;
using SimpleMedia.Services.DTOs.Group.Request;
using SimpleMedia.Services.DTOs.Group.Response;
using SimpleMedia.Services.DTOs.Post.Response;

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

        public async Task<GroupExtendedDataResponseModel?> GetGroupDetailsAsync(Guid id, string? userId)
        {
            GroupExtendedDataResponseModel? groupDetails = null;
            Group? group = await this._groupRepository
                .AllAsNoTracking()
                .Include(g => g.Members)
                .Include(g => g.Posts)
                .ThenInclude(p => p.PostLikes)
                .Include(g => g.Posts)
                .ThenInclude(p => p.Tag)
                .Include(g => g.Posts)
                .ThenInclude(p => p.User)
                .Include(g => g.GroupOwner)
                .Where(g => g.Id == id)
                .FirstOrDefaultAsync();

            if (group != null)
            {
                groupDetails = new GroupExtendedDataResponseModel()
                {
                    Id = group.Id,
                    Name = group.Name,
                    Description = group.Description,
                    CreatedOn = group.CreatedOn,
                    MemberCount = group.Members.Count(),
                    IsMember = group.Members.Any(m => m.UserId == userId),
                    OwnerUserName = group.GroupOwner.UserName!,
                    Posts = group.Posts.Select(p => new GetAllPostsResponseModel()
                    {
                        Id = p.Id,
                        Title = p.Title,
                        LikesCount = p.PostLikes.Count(),
                        UserName = p.User.UserName!,
                        CreatedOn = p.CreatedOn,
                        TagName = p.Tag.Name
                    })
                };
            }

            return groupDetails;
        }

        public async Task<GroupFormDataResponseModel?> GetGroupForEditingAsync(Guid id, string userId)
        {
            Group? group = await this._groupRepository
                .AllAsNoTracking()
                .FirstOrDefaultAsync(g => g.Id == id);

            if (group == null)
            {
                return null;
            }

            if (group.GroupOwnerId != userId)
            {
                throw new UnauthorizedAccessException("You cannot edit a group you do not own!");
            }

            GroupFormDataResponseModel response = new GroupFormDataResponseModel()
            {
                Name = group.Name,
                Description = group.Description
            };

            return response;
        }

        public async Task EditGroupAsync(Guid groupId, GroupFormRequestData requestData)
        {
            Group? group = this._groupRepository
                .AllAsNoTracking()
                .FirstOrDefault(g => g.Id == groupId);

            if (group == null)
            {
                throw new InvalidOperationException("Group not found.");
            }

            group.Name = requestData.Name;
            group.Description = requestData.Description;

            this._groupRepository.Update(group);
            await this._groupRepository.SaveChangesAsync();
        }

        public async Task<GroupDeleteResponseModel?> GetGroupForDeletionAsync(Guid id, string userId)
        {
            Group? group = await this._groupRepository
                .AllAsNoTracking()
                .FirstOrDefaultAsync(g => g.Id == id);

            if (group == null)
            {
                return null;
            }

            if (group.GroupOwnerId != userId)
            {
                throw new UnauthorizedAccessException("You cannot delete a group that you do not own!");
            }

            GroupDeleteResponseModel response = new GroupDeleteResponseModel()
            {
                Id = group.Id,
                Name = group.Name,
                CreatedOn = group.CreatedOn
            };

            return response;
        }

        public async Task DeleteGroupAsync(Guid groupId)
        {
            Group? group = this._groupRepository
                .AllAsNoTracking()
                .FirstOrDefault(g => g.Id == groupId);

            if (group == null)
            {
                throw new InvalidOperationException("Group not found!");
            }

            this._groupRepository.Remove(group);
            await this._groupRepository.SaveChangesAsync();
        }

        public async Task JoinGroupAsync(Guid groupId, string userId)
        {
            bool groupExists = this._groupRepository
                .AllAsNoTracking()
                .Any(g => g.Id == groupId);

            if (!groupExists)
            {
                throw new InvalidOperationException("Group not found!");
            }

            UserGroup newGroupMember = new UserGroup()
            {
                UserId = userId,
                GroupId = groupId,
                JoinedOn = DateTime.UtcNow
            };

            await this._userGroupRepository.AddAsync(newGroupMember);
            await this._userGroupRepository.SaveChangesAsync();
        }

        public async Task LeaveGroupAsync(Guid groupId, string userId)
        {
            Group? group = await this._groupRepository
                .AllAsNoTracking()
                .FirstOrDefaultAsync(g => g.Id == groupId);

            if (group == null)
            {
                throw new InvalidOperationException("Group not found!");
            }

            UserGroup? membership = await this._userGroupRepository
                .AllAsNoTracking()
                .FirstOrDefaultAsync(ug => ug.UserId == userId && ug.GroupId == groupId);

            if (membership == null)
            {
                throw new InvalidOperationException("You are not a member of this group!");
            }

            this._userGroupRepository.Remove(membership);

            if (group.GroupOwnerId == userId)
            {
                UserGroup? nextOwner = await this._userGroupRepository
                    .AllAsNoTracking()
                    .Where(ug => ug.GroupId == groupId && ug.UserId != userId)
                    .OrderBy(ug => ug.JoinedOn)
                    .FirstOrDefaultAsync();

                if (nextOwner == null)
                {
                    this._groupRepository.Remove(group);
                }
                else
                {
                    group.GroupOwnerId = nextOwner.UserId;
                    this._groupRepository.Update(group);
                }
            }

            await this._groupRepository.SaveChangesAsync();
        }

        public async Task<IEnumerable<GroupDropDownResponseModel>> GetJoinedGroupsAsync(string userId)
        {
            IEnumerable<GroupDropDownResponseModel> joinedGroups = await this._userGroupRepository
                .AllAsNoTracking()
                .Where(ug => ug.UserId == userId)
                .Select(ug => new GroupDropDownResponseModel()
                {
                    Id = ug.GroupId,
                    Name = ug.Group.Name
                })
                .ToArrayAsync();

            return joinedGroups;
        }

        public async Task<bool> CheckGroupExistsAsync(Guid groupId)
        {
            return await this._groupRepository
                .AllAsNoTracking()
                .AnyAsync(g => g.Id == groupId);
        }

        public async Task<bool> IsUserOwnerOfGroupAsync(Guid groupId, string userId)
        {
            bool isOwner = await this._groupRepository
                .AllAsNoTracking()
                .AnyAsync(g => g.Id == groupId && g.GroupOwnerId == userId);

            return isOwner;
        }

        public async Task DeleteAllGroupsByUserAsync(string userId)
        {
            IEnumerable<Group> groups = this._groupRepository
                .AllAsNoTracking()
                .Where(g => g.GroupOwnerId == userId)
                .ToArray();

            this._groupRepository.RemoveRange(groups);
            await this._groupRepository.SaveChangesAsync();
        }
    }
}
