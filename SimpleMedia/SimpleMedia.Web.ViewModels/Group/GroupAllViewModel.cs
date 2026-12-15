namespace SimpleMedia.Web.ViewModels.Group
{
    public class GroupAllViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public int MemberCount { get; set; }
    }
}
