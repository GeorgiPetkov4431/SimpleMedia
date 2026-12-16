namespace SimpleMedia.Services.DTOs.Group.Response
{
    public class GroupDeleteResponseModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public DateTime CreatedOn { get; set; }
    }
}
