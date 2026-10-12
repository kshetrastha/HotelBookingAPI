using hotelBooking.Application.Features.Master.Command.CreateMasterAmenities;
using hotelBooking.Application.Features.Master.Command.CreateMealType;
using hotelBooking.Application.Features.Master.Command.DeleteMealType;
using hotelBooking.Application.Features.Master.Command.UpdateMasterAmenities;
using hotelBooking.Application.Features.Master.Command.UpdateMealType;
using hotelBooking.Application.Features.Master.Queries.GetMealTypeDetail;
using hotelBooking.Application.Features.Master.Queries.GetMealTypeDropdown;
using hotelBooking.Application.Features.Master.Queries.GetMealTypeList;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Master
{
    [Route("api/Master/[controller]")]
    [Authorize]
    public class MealTypeController : BaseController
    {
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateMealTypeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateMealTypeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        
        [HttpGet("GetDetail")]
        public async Task<IActionResult> GetDetail([FromQuery] GetMealTypeDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete([FromQuery] DeleteMealTypeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("GetList")]
        public async Task<IActionResult> GetList([FromBody] GetMealTypeListQuery command)
        {
            return Ok(await Mediator.Send(command));
        }
       
        [HttpGet("GetDropdown")]
        public async Task<IActionResult> GetDropdown([FromQuery] GetMealTypeDropDownQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
    }
}
