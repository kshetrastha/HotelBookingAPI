using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.FrontDesk.Controllers.Common;
[Area("FrontDesk")]
[Authorize]
public class FrontDeskBaseController : Controller
{
}
