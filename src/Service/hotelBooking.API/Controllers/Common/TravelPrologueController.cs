using hotelBooking.Application.Features.TravelPrologue.Command;
using hotelBooking.Application.Features.TravelPrologue.Queries.GetCities;
using hotelBooking.Application.Features.TravelPrologue.Queries.GetHotelDetailByHotelId;
using hotelBooking.Application.Features.TravelPrologue.Queries.GetHotelList;
using hotelBooking.Application.Features.TravelPrologue.Queries.GetRoomRates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Common
{
    public class TravelPrologueController : BaseController
    {
        [HttpPost("GetCities")]
        public async Task<IActionResult> GetCities([FromBody] GetCitiesQuery query)
        {
            query.GetCitiesEndpoint = "MSFHotelStaticData/GetCities";
            return Ok(await Mediator.Send(query));
        }

        [HttpPost("GetHotelDetailByHotelID")]
        public async Task<IActionResult> GetHotelDetailByHotelID([FromBody] GetHotelDetailByHotelIdQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPost("GetHotelList")]
        public async Task<IActionResult> GetHotelList([FromBody] GetTPHotelListQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPost("GetRoomRates")]
        public async Task<IActionResult> GetRoomRates([FromBody] GetRoomRatesQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
        [HttpPost("BookHotel")]
        public async Task<IActionResult> BookHotel([FromBody] BookHotelCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        [HttpPost("Cancel")]
        public async Task<IActionResult> Cancel([FromBody] CancelBookingCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [Authorize]
        [HttpPost("SyncCity")]
        public async Task<IActionResult> SyncCity([FromBody] SyncCityCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        [Authorize]
        [HttpPost("SyncHotelDetails")]
        public async Task<IActionResult> SyncHotelDetails()
        {
            return Ok(await Mediator.Send(new SyncHotelDetailCommand()));
        }

        //[HttpGet("GetCachedHotelsByCity")]
        //public async Task<IActionResult> GetCachedHotelsByCity([FromQuery] string cityName)
        //{
        //    return Ok(await Mediator.Send(new GetCachedHotelsByCityQuery { CityName = cityName }));
        //}
    }
}
