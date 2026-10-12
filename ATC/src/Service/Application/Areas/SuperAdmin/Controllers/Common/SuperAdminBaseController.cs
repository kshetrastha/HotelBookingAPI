using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Common
{
    [Area("SuperAdmin")]
    [Authorize]
    public class SuperAdminBaseController : Controller
    {
    }
}
