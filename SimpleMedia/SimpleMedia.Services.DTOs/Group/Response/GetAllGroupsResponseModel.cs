namespace SimpleMedia.Services.DTOs.Group.Response
{
    public class GetAllGroupsResponseModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public int MemberCount { get; set; }
    }
}
