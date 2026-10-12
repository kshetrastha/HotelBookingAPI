using hotelBooking.Application.Features.Client.Queries.BookingList;
using hotelBooking.Application.Features.Client.Queries.LoyaltyTransaction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Client
{
    [Authorize]
    //[AllowAnonymous]
    public class ClientBookingController : BaseController
    {
        [HttpPost("GetList")]
        public async Task<IActionResult> GetList([FromBody] BookingListQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPost("LoyaltyLog")]
        public async Task<IActionResult> LoyaltyLog([FromBody] LoyaltyTransactionQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
    }
}
