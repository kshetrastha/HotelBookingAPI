using hotelBooking.Application.Features.Transfer.Command.CreateTransferZone;
using hotelBooking.Application.Features.Transfer.Command.UpdateTransferZone;
using hotelBooking.Application.Features.Transfer.Queries.TransferZoneDetail;
using hotelBooking.Application.Features.Transfer.Queries.TransferZoneDropdown;
using hotelBooking.Application.Features.Transfer.Queries.TransferZoneList;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Transfer;

public class TransferZoneController : BaseController
{
    [HttpPost("Create")]
    public async Task<IActionResult> Create([FromBody] CreateTransferZoneCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("Detail")]
    public async Task<IActionResult> Detail([FromQuery] TransferZoneDetailQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpPut("Update")]
    public async Task<IActionResult> Update([FromBody] UpdateTransferZoneCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpPost("GetList")]
    public async Task<IActionResult> GetList([FromBody] TransferZoneListQuery command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("Dropdown")]
    public async Task<IActionResult> Dropdown([FromQuery] TransferZoneDropdownQuery command)
    {
        return Ok(await Mediator.Send(command));
    }

}
