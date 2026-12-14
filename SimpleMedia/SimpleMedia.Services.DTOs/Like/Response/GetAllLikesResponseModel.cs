namespace SimpleMedia.Services.DTOs.Like.Response
{
    public class GetAllLikesResponseModel
    {
        public int PostId { get; set; }

        public string Title { get; set; } = null!;

        public string UserName { get; set; } = null!;

        public DateTime CreatedOn { get; set; }
    }
}
