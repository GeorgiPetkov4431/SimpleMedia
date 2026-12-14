namespace SimpleMedia.Services.DTOs.Comment.Response
{
    public class GetAllCommentsResponseModel
    {
        public string UserName { get; set; } = null!;

        public string Content { get; set; } = null!;

        public DateTime CreatedOn { get; set; }
    }
}
