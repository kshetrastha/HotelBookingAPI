using hotelBooking.Application.Features.Master.Command.CreateMasterFacilities;
using hotelBooking.Application.Features.Master.Command.DeleteMasterFacilities;
using hotelBooking.Application.Features.Master.Command.UpdateMasterFacilities;
using hotelBooking.Application.Features.Master.Queries.GetMasterFacilitiesDetail;
using hotelBooking.Application.Features.Master.Queries.GetMasterFacilitiesList;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Master
{
    [Route("api/Master/[controller]")]
    [Authorize]
    public class FacilitiesController : BaseController
    {

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateMasterFacilitiesCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetDetail")]
        public async Task<IActionResult> GetDetail([FromQuery] GetMasterFacilitiesDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateMasterFacilitiesCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("GetList")]
        public async Task<IActionResult> GetList([FromBody] GetMasterFacilitiesListQuery command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete([FromQuery] DeleteMasterFacilitiesCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
    }
}
