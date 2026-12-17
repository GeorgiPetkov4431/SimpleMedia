using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleMedia.Services.Contracts;
using SimpleMedia.Services.DTOs.Post.Response;
using SimpleMedia.Web.ViewModels;
using SimpleMedia.Web.ViewModels.Post;
using System.Diagnostics;

using static SimpleMedia.Common.ApplicationConstants;

namespace SimpleMedia.Controllers
{
    public class HomeController : BaseController
    {
        private readonly ILogger<HomeController> _logger;

        private readonly IPostService _postService;

        public HomeController(ILogger<HomeController> logger, IPostService postService)
        {
            _logger = logger;
            _postService = postService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<GetAllPostsResponseModel>? topPostsResponseData = await this._postService
                .GetTopPostsAsync();

            IEnumerable<PostAllViewModel> topPosts = new List<PostAllViewModel>();
            
            if (topPostsResponseData != null)
            {
                topPosts = topPostsResponseData
                .Select(p => new PostAllViewModel()
                {
                    Id = p.Id,
                    Title = p.Title,
                    UserName = p.UserName,
                    CreatedOn = p.CreatedOn.ToString(DateTimeFormat),
                    LikesCount = p.LikesCount,
                    TagName = p.TagName
                })
                .ToArray();
            }

            return View(topPosts);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        [AllowAnonymous]
        public IActionResult Error(int? statusCode)
        {
            int responseStatusCode = statusCode ?? StatusCodes.Status500InternalServerError;
            HttpContext.Response.StatusCode = responseStatusCode;
            ViewData["RequestId"] = Activity.Current?.Id ?? HttpContext.TraceIdentifier;

            switch (responseStatusCode)
            {
                case StatusCodes.Status400BadRequest:
                    return View("BadRequest");
                case StatusCodes.Status404NotFound:
                    return View("NotFound");
                case StatusCodes.Status500InternalServerError:
                    return View("ServerError");
            }

            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
