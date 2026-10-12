using hotelBooking.Application.Features.Hotel.Command.CreateCountryGroup;
using hotelBooking.Application.Features.Hotel.Command.DeleteCountryGroup;
using hotelBooking.Application.Features.Hotel.Command.UpdateCountryGroup;
using hotelBooking.Application.Features.Hotel.Queries.GetCountryGroupDetail;
using hotelBooking.Application.Features.Hotel.Queries.GetCountryGroupList;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Hotel
{
    [Route("api/Hotel/[controller]")]
    [Authorize]
    public class CountryGroupController : BaseController
    {
        [HttpPost("Create")]
        [MustHavePermission(DefaultActions.Create, DefaultResource.CountryGroup)]

        public async Task<IActionResult>  Create(CreateCountryGroupCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        [HttpGet("GetDetail")]
        [MustHavePermission(DefaultActions.View, DefaultResource.CountryGroup)]

        public async Task<IActionResult> GetDetail([FromQuery] GetCountryGroupDetailQuery command)
        {
            return Ok(await Mediator.Send(command));
        }
        [HttpPost("GetAll")]
        [MustHavePermission(DefaultActions.View, DefaultResource.CountryGroup)]

        public async Task<IActionResult> GetAll([FromBody] GetCountryGroupListQuery command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("Update")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.CountryGroup)]

        public async Task<IActionResult> Update([FromBody] UpdateCountryGroupCommand command)
        {
            return Ok(await Mediator.Send(command));
        }  
        [HttpPut("Delete")]
        [MustHavePermission(DefaultActions.Delete, DefaultResource.CountryGroup)]

        public async Task<IActionResult> Delete([FromBody] DeleteCountryGroupCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
    }
}
