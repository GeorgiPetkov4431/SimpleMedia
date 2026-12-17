using Microsoft.AspNetCore.Mvc;

namespace SimpleMedia.Areas.Admin.Controllers
{
    public class HomeController : BaseAdminController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
