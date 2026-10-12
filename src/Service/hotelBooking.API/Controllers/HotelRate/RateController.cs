using hotelBooking.Application.Features.HotelRates.Command.CreateChargeables;
using hotelBooking.Application.Features.HotelRates.Command.DeleteChargeables;
using hotelBooking.Application.Features.HotelRates.Command.UpdateChargeables;
using hotelBooking.Application.Features.HotelRates.Command.UpdateExtraBed;
using hotelBooking.Application.Features.HotelRates.Command.UpdateMealPlan;
using hotelBooking.Application.Features.HotelRates.Command.UpdateRate;
using hotelBooking.Application.Features.HotelRates.Queries.GetAllRates;
using hotelBooking.Application.Features.HotelRates.Queries.GetChargeableDetail;
using hotelBooking.Application.Features.HotelRates.Queries.GetChargeableList;
using hotelBooking.Application.Features.HotelRates.Queries.RateAllotmentSummary;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.HotelRate
{
    [Route("api/Hotel/[controller]")]
    [Authorize]
    public class RateController : BaseController
    {
        [HttpGet("GetList")]
        [MustHavePermission(DefaultActions.View, DefaultResource.HotelRate)]

        public async Task<IActionResult> GetList([FromQuery] GetAllRatesQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPut("UpdateRate")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.HotelRate)]

        public async Task<IActionResult> UpdateRate(UpdateRateCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("RateAllotmentSummary")]
        [MustHavePermission(DefaultActions.View, DefaultResource.HotelRate)]

        public async Task<IActionResult> RateAllotmentSummary([FromQuery] RateAllotmentSummaryQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPost("Chargeables/Create")]
        [MustHavePermission(DefaultActions.Create, DefaultResource.RateParameter)]

        public async Task<IActionResult> Create(CreateChargeablesCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut("Chargeables/Update")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.RateParameter)]

        public async Task<IActionResult> Update(UpdateChargeablesCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("Chargeables/GetList")]
        [MustHavePermission(DefaultActions.View, DefaultResource.RateParameter)]

        public async Task<IActionResult> GetList([FromQuery]GetChargeableListQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("Chargeables/GetDetail")]
        [MustHavePermission(DefaultActions.View, DefaultResource.RateParameter)]

        public async Task<IActionResult> GetDetail([FromQuery] GetChargeableDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpDelete("Chargeables/Delete")]
        [MustHavePermission(DefaultActions.Delete, DefaultResource.RateParameter)]

        public async Task<IActionResult> Delete([FromQuery]DeleteChargeablesCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut("MealPlan/Update")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.RateParameter)]
        public async Task<IActionResult> Update([FromBody] UpdateMealPlanCommand command)
        {
            return Ok(await Mediator.Send(command));
        }        
        
        [HttpPut("ExtraBed/Update")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.RateParameter)]
        public async Task<IActionResult> Update([FromBody] UpdateExtraBedCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

    }
}
