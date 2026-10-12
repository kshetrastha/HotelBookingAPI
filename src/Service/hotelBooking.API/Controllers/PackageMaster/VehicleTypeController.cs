using hotelBooking.Application.Features.PackageMaster.Command.CreateVehicleType;
using hotelBooking.Application.Features.PackageMaster.Command.DeleteVehicleType;
using hotelBooking.Application.Features.PackageMaster.Command.UpdateVehicleType;
using hotelBooking.Application.Features.PackageMaster.Queries.VehicleTypeDetail;
using hotelBooking.Application.Features.PackageMaster.Queries.VehicleTypeDropdown;
using hotelBooking.Application.Features.PackageMaster.Queries.VehicleTypeList;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.PackageMaster;

[Route("api/Master/[controller]")]
[Authorize]
public class VehicleTypeController : BaseController
{
    [HttpPost("Create")]
    [MustHavePermission(DefaultActions.Create, DefaultResource.Master)]
    public async Task<IActionResult> Create([FromBody] CreateVehicleTypeCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("Detail")]
    [MustHavePermission(DefaultActions.View, DefaultResource.Master)]
    public async Task<IActionResult> GetDetail([FromQuery] VehicleTypeDetailQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpPut("Update")]
    [MustHavePermission(DefaultActions.Update, DefaultResource.Master)]
    public async Task<IActionResult> Update([FromBody] UpdateVehicleTypeCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpDelete("Delete")]
    [MustHavePermission(DefaultActions.Delete, DefaultResource.Master)]
    public async Task<IActionResult> Delete([FromQuery] DeleteVehicleTypeCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpPost("GetList")]
    [MustHavePermission(DefaultActions.View, DefaultResource.Master)]
    public async Task<IActionResult> GetList([FromBody] VehicleTypeListQuery command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("Dropdown")]
    public async Task<IActionResult> Dropdown([FromQuery] VehicleTypeDropdownQuery query)
    {
        return Ok(await Mediator.Send(query));
    }
}
