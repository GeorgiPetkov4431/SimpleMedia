using SimpleMedia.Services.DTOs.Post.Response;

namespace SimpleMedia.Services.DTOs.Group.Response
{
    public class GroupExtendedDataResponseModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public DateTime CreatedOn { get; set; }

        public int MemberCount { get; set; }

        public bool IsMember { get; set; }

        public string OwnerUserName { get; set; } = null!;

        public IEnumerable<GetAllPostsResponseModel> Posts { get; set; }
            = new List<GetAllPostsResponseModel>();
    }
}
