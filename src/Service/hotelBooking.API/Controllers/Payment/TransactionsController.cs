using hotelBooking.Application.Features.Hotel.Queries.GetHotelTransaction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Payment
{
    [Authorize]
    public class TransactionsController : BaseController
    {
        [HttpPost("Hotel")]
        public async Task<IActionResult> Hotel([FromBody] GetHotelTransactionQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
    }
}
