using hotelBooking.Application.Features.Master.Command.CreatePhotoCategory;
using hotelBooking.Application.Features.Master.Command.DeletePhotoCategory;
using hotelBooking.Application.Features.Master.Command.UpdatePhotoCategory;
using hotelBooking.Application.Features.Master.Queries.GetAllPhotoCategory;
using hotelBooking.Application.Features.Master.Queries.GetPhotoCategoryDetail;
using hotelBooking.Application.Features.Master.Queries.GetPhotoCategoryList;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Master
{
    [Route("api/Master/[controller]")]
    [Authorize]
    public class PhotoCategoryController : BaseController
    {
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreatePhotoCategoryCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetDetail")]
        public async Task<IActionResult> GetDetail([FromQuery] GetPhotoCategoryDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] UpdatePhotoCategoryCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("GetList")]
        public async Task<IActionResult> GetList([FromBody] GetPhotoCategoryListQuery command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await Mediator.Send(new GetAllPhotoCategoryQuery()));
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete([FromQuery] DeletePhotoCategoryCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
    }
}
