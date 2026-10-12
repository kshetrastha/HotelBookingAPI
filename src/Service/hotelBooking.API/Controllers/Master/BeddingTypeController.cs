using hotelBooking.Application.Features.Master.Command.CreateBeddingType;
using hotelBooking.Application.Features.Master.Command.DeleteBeddingType;
using hotelBooking.Application.Features.Master.Command.UpdateBeddingType;
using hotelBooking.Application.Features.Master.Queries.GetAllBedding;
using hotelBooking.Application.Features.Master.Queries.GetBeddingTypeDetail;
using hotelBooking.Application.Features.Master.Queries.GetBeddingTypeList;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Master
{
    [Authorize]
    [Route("api/Master/[controller]")]
    public class BeddingTypeController : BaseController
    {
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateBeddingTypeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetDetail")]
        public async Task<IActionResult> GetDetail([FromQuery] GetBeddingTypeDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateBeddingTypeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("GetList")]
        public async Task<IActionResult> GetList([FromBody] GetBeddingTypeListQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete([FromQuery] DeleteBeddingTypeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll([FromQuery] GetAllBeddingQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
    }
}
