using SimpleMedia.Web.ViewModels.Post;

namespace SimpleMedia.Web.ViewModels.Group
{
    public class GroupDetailsViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public string CreatedOn { get; set; } = null!;

        public int MemberCount { get; set; }

        public bool IsMember { get; set; }

        public string OwnerUserName { get; set; } = null!;

        public IEnumerable<PostAllViewModel> Posts { get; set; }
            = new List<PostAllViewModel>();
    }
}
