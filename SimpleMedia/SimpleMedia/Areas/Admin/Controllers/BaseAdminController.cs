using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static SimpleMedia.Common.ApplicationConstants;

namespace SimpleMedia.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = AdminRoleName)]
    public abstract class BaseAdminController : Controller
    {
        
    }
}
