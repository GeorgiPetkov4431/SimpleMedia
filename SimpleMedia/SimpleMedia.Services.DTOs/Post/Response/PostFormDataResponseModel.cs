using SimpleMedia.Services.DTOs.Tag.Response;

namespace SimpleMedia.Services.DTOs.Post.Response
{
    public class PostFormDataResponseModel
    {
        public string Title { get; set; } = null!;

        public string Content { get; set; } = null!;

        public int TagId { get; set; }

        public IEnumerable<TagDropDownResponseModel> Tags { get; set; }
            = new List<TagDropDownResponseModel>();
    }
}
