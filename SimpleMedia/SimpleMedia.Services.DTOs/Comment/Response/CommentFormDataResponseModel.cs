namespace SimpleMedia.Services.DTOs.Comment.Response
{
    public class CommentFormDataResponseModel
    {
        public int PostId { get; set; }

        public string PostAuthorUserName { get; set; } = null!;
    }
}
