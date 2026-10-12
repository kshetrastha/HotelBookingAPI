using hotelBooking.Application.Features.Enquiries.Command.CreateEnquiry;
using hotelBooking.Application.Features.Enquiries.Queries.PaginatedEnquiry;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Enquiry
{
    [Authorize]
    public class EnquiryController : BaseController
    {
        [HttpPost("Create")]
        [AllowAnonymous]
        public async Task<IActionResult> Create([FromBody] CreateEnquiryCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("GetList")]
        public async Task<IActionResult> GetList([FromBody] PaginatedEnquiryQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
    }
}
