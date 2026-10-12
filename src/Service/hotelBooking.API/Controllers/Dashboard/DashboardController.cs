using hotelBooking.Application.Features.Dashboard.Queries.GetDashboardInfo;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Dashboard;

public class DashboardController : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetDashboardInfoQuery command)
    {
        return Ok(await Mediator.Send(command));
    }
}
