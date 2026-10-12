using hotelBooking.Application.Features.Transfer.Command.CreateTransferPlace;
using hotelBooking.Application.Features.Transfer.Command.DeleteTransferPlace;
using hotelBooking.Application.Features.Transfer.Command.UpdateTransferPlace;
using hotelBooking.Application.Features.Transfer.Queries.TransferPlaceCities;
using hotelBooking.Application.Features.Transfer.Queries.TransferPlaceDetail;
using hotelBooking.Application.Features.Transfer.Queries.TransferPlaceList;
using hotelBooking.Application.Features.Transfer.Queries.TransferPlaceSearch;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Transfer;

public class TransferPlaceController : BaseController
{
    [HttpPost("Create")]
    public async Task<IActionResult> Create([FromBody] CreateTransferPlaceCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("Detail")]
    public async Task<IActionResult> Detail([FromQuery] TransferPlaceDetailQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpPut("Update")]
    public async Task<IActionResult> Update([FromBody] UpdateTransferPlaceCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpPost("GetList")]
    public async Task<IActionResult> GetList([FromBody] TransferPlaceListQuery command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpDelete("Delete")]
    public async Task<IActionResult> Delete([FromQuery] DeleteTransferPlaceCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("Dropdown")]
    public async Task<IActionResult> Dropdown([FromQuery] TransferPlaceSearchQuery command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("CityDropdown")]
    public async Task<IActionResult> CityDropdown([FromQuery] TransferPlaceCitiesQuery command)
    {
        return Ok(await Mediator.Send(command));
    }
}
