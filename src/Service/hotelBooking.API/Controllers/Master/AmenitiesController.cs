using hotelBooking.Application.Features.Master.Command.CreateMasterAmenities;
using hotelBooking.Application.Features.Master.Command.DeleteMasterAmenities;
using hotelBooking.Application.Features.Master.Command.UpdateMasterAmenities;
using hotelBooking.Application.Features.Master.Queries.GetAmenitiesDetail;
using hotelBooking.Application.Features.Master.Queries.GetMasterAmenitiesList;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Master
{
    [Route("api/Master/[controller]")]
    [Authorize]
    public class AmenitiesController : BaseController
    {
        [HttpPost("Create")]
        [MustHavePermission(DefaultActions.Create, DefaultResource.Master)]
        public async Task<IActionResult> Create([FromBody] CreateMasterAmenitiesCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetDetail")]
        [MustHavePermission(DefaultActions.View, DefaultResource.Master)]
        public async Task<IActionResult> GetDetail([FromQuery] GetAmenitiesDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPut("Update")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.Master)]
        public async Task<IActionResult> Update([FromBody] UpdateMasterAmenitiesCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("Delete")]
        [MustHavePermission(DefaultActions.Delete, DefaultResource.Master)]
        public async Task<IActionResult> Delete([FromQuery] DeleteMasterAmenitiesCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("GetList")]
        [MustHavePermission(DefaultActions.View, DefaultResource.Master)]
        public async Task<IActionResult> GetList([FromBody] GetMasterAmenitiesListQuery command)
        {
            return Ok(await Mediator.Send(command));
        }
    }
}
