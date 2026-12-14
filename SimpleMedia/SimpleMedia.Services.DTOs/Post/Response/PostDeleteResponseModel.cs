namespace SimpleMedia.Services.DTOs.Post.Response
{
    public class PostDeleteResponseModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string UserName { get; set; } = null!;

        public DateTime CreatedOn { get; set; }
    }
}
