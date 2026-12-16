namespace SimpleMedia.Services.DTOs.Group.Request
{
    public class GroupFormRequestData
    {
        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public string CreatorUserId { get; set; } = null!;
    }
}
