namespace SimpleMedia.Services.DTOs.Post.Request
{
    public class PostFormRequestData
    {
        public string Title { get; set; } = null!;

        public string Content { get; set; } = null!;

        public int TagId { get; set; }

        public Guid? GroupId { get; set; }
    }
}
