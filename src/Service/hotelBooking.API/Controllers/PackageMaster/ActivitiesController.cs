using hotelBooking.Application.Features.PackageMaster.Command.CreateActivity;
using hotelBooking.Application.Features.PackageMaster.Command.DeleteActivity;
using hotelBooking.Application.Features.PackageMaster.Command.UpdateActivity;
using hotelBooking.Application.Features.PackageMaster.Queries.ActivityDetail;
using hotelBooking.Application.Features.PackageMaster.Queries.ActivityList;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.PackageMaster;
[Route("api/Master/[controller]")]
[Authorize]
public class ActivitiesController : BaseController
{
    [HttpPost("Create")]
    [MustHavePermission(DefaultActions.Create, DefaultResource.Master)]
    public async Task<IActionResult> Create([FromBody] CreateActivityCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("Detail")]
    [MustHavePermission(DefaultActions.View, DefaultResource.Master)]
    public async Task<IActionResult> GetDetail([FromQuery] ActivityDetailQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpPut("Update")]
    [MustHavePermission(DefaultActions.Update, DefaultResource.Master)]
    public async Task<IActionResult> Update([FromBody] UpdateActivityCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpDelete("Delete")]
    [MustHavePermission(DefaultActions.Delete, DefaultResource.Master)]
    public async Task<IActionResult> Delete([FromQuery] DeleteActivityCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpPost("GetList")]
    [MustHavePermission(DefaultActions.View, DefaultResource.Master)]
    public async Task<IActionResult> GetList([FromBody] ActivityListQuery command)
    {
        return Ok(await Mediator.Send(command));
    }
}
