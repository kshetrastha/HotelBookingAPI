using hotelBooking.Application.Features.Forex.Command.CreateCurrencyRate;
using hotelBooking.Application.Features.Forex.Command.DeleteCurrencyRate;
using hotelBooking.Application.Features.Forex.Command.UpdateCurrencyRate;
using hotelBooking.Application.Features.Forex.Queries.CurrencyRateDetail;
using hotelBooking.Application.Features.Forex.Queries.CurrencyRateList;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Forex;

public class CurrencyRateController : BaseController
{
    [HttpPost("Create")]
    public async Task<IActionResult> Create([FromBody] CreateCurrencyRateCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("Detail")]
    public async Task<IActionResult> Detail([FromQuery] CurrencyRateDetailQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpPut("Update")]
    public async Task<IActionResult> Update([FromBody] UpdateCurrencyRateCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpDelete("Delete")]
    public async Task<IActionResult> Delete([FromQuery] DeleteCurrencyRateCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpPost("GetList")]
    public async Task<IActionResult> GetList([FromBody] CurrencyRateListQuery query)
    {
        return Ok(await Mediator.Send(query));
    }
}
