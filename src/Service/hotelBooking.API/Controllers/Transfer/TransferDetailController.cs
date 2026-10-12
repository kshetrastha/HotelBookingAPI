using hotelBooking.Application.Features.Transfer.Command.CreateTransferCancellation;
using hotelBooking.Application.Features.Transfer.Command.CreateTransferDetail;
using hotelBooking.Application.Features.Transfer.Command.CreateTransferPrice;
using hotelBooking.Application.Features.Transfer.Command.UpdateTransferCancellation;
using hotelBooking.Application.Features.Transfer.Command.UpdateTransferDetail;
using hotelBooking.Application.Features.Transfer.Command.UpdateTransferPrice;
using hotelBooking.Application.Features.Transfer.Queries.DetailTransferQ;
using hotelBooking.Application.Features.Transfer.Queries.TransferCancellationDetail;
using hotelBooking.Application.Features.Transfer.Queries.TransferCancellationList;
using hotelBooking.Application.Features.Transfer.Queries.TransferDetailList;
using hotelBooking.Application.Features.Transfer.Queries.TransferPriceDetail;
using hotelBooking.Application.Features.Transfer.Queries.TransferPriceList;
using hotelBooking.Application.Features.Transfer.Queries.TransferVehicleTypeList;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Transfer;

public class TransferDetailController : BaseController
{
    [HttpPost("Create")]
    public async Task<IActionResult> Create([FromBody] CreateTransferDetailCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("Detail")]
    public async Task<IActionResult> Detail([FromQuery] DetailTransferQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpPut("Update")]
    public async Task<IActionResult> Update([FromBody] UpdateTransferDetailCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpPost("GetList")]
    public async Task<IActionResult> GetList([FromBody] TransferDetailListQuery command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("VehicleList")]
    public async Task<IActionResult> VehicleList([FromQuery] TransferVehicleTypeListQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    #region Cancellation
    [HttpPost("Cancellation/Create")]
    public async Task<IActionResult> CreateCancellation([FromBody] CreateTransferCancellationCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpPut("Cancellation/Update")]
    public async Task<IActionResult> UpdateCancellation([FromBody] UpdateTransferCancellationCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("Cancellation/List")]
    public async Task<IActionResult> CancellationList([FromQuery] TransferCancellationListQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpGet("Cancellation/Detail")]
    public async Task<IActionResult> CancellationDetail([FromQuery] TransferCancellationDetailQuery query)
    {
        return Ok(await Mediator.Send(query));
    }
    #endregion

    #region Price
    [HttpPost("Price/Create")]
    public async Task<IActionResult> CreatePrice([FromBody] CreateTransferPriceCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("Price/Detail")]
    public async Task<IActionResult> PriceDetail([FromQuery] TransferPriceDetailQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpPut("Price/Update")]
    public async Task<IActionResult> UpdatePrice([FromBody] UpdateTransferPriceCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("Price/List")]
    public async Task<IActionResult> PriceList([FromQuery] TransferPriceListQuery command)
    {
        return Ok(await Mediator.Send(command));
    }
    #endregion
}
