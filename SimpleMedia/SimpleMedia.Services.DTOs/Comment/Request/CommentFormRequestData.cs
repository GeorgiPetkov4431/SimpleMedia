namespace SimpleMedia.Services.DTOs.Comment.Request
{
    public class CommentFormRequestData
    {
        public string Content { get; set; } = null!;

        public int PostId { get; set; }

        public string PostAuthorUserName { get; set; } = null!;
    }
}
