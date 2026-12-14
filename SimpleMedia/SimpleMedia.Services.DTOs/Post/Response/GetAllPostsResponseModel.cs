namespace SimpleMedia.Services.DTOs.Post.Response
{
    public class GetAllPostsResponseModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string UserName { get; set; } = null!;

        public DateTime CreatedOn { get; set; }

        public int LikesCount { get; set; }

        public string TagName { get; set; } = null!;
    }
}
