using hotelBooking.Application.Features.DynamicPages.Command.UpdateDynamicPage;
using hotelBooking.Application.Features.DynamicPages.Queries.GetAllPage;
using hotelBooking.Application.Features.DynamicPages.Queries.GetPageDetail;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.DynamicPages
{
    [Route("api/[controller]")]
    [Authorize]
    public class DynamiPageController : BaseController
    {
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll([FromQuery] GetAllPageQuery command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("Detail")]
        [AllowAnonymous]
        public async Task<IActionResult> Detail([FromQuery] GetPageDetailQuery command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateDynamicPageCommand command)
        {
            return Ok(await Mediator.Send(command));
        }


    }
}
