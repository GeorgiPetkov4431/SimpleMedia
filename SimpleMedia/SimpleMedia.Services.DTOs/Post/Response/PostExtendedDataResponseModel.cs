using SimpleMedia.Services.DTOs.Comment.Response;

namespace SimpleMedia.Services.DTOs.Post.Response
{
    public class PostExtendedDataResponseModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string Content { get; set; } = null!;

        public string UserName { get; set; } = null!;

        public DateTime CreatedOn { get; set; }

        public string TagName { get; set; } = null!;

        public int LikesCount { get; set; }

        public bool LikedByCurrentUser { get; set; }

        public IEnumerable<GetAllCommentsResponseModel> Comments { get; set; }
            = new List<GetAllCommentsResponseModel>();
    }
}
