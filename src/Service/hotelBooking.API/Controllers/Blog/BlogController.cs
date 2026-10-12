using hotelBooking.Application.Features.Blog.Command.CreateBlog;
using hotelBooking.Application.Features.Blog.Command.IncreaseView;
using hotelBooking.Application.Features.Blog.Command.UpdateContent;
using hotelBooking.Application.Features.Blog.Queries.BlogDetail;
using hotelBooking.Application.Features.Blog.Queries.CategoryCount;
using hotelBooking.Application.Features.Blog.Queries.GetPaginatedBlog;
using hotelBooking.Application.Features.Blog.Queries.GetPopularBlog;
using hotelBooking.Application.Features.GuideAndTips.Command.CreateTour;
using hotelBooking.Application.Features.GuideAndTips.Command.EditTour;
using hotelBooking.Application.Features.GuideAndTips.Command.UpdateContent;
using hotelBooking.Application.Features.GuideAndTips.Queries.GetPaginatedTour;
using hotelBooking.Application.Features.GuideAndTips.Queries.GetTourById;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Blog
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogController : BaseController
    {
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateBlogCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("UpdateContent")]
        public async Task<IActionResult> UpdateContent([FromBody] UpdateBlogContentCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("GetList")]
        [AllowAnonymous]
        public async Task<IActionResult> GetList([FromBody] GetPaginatedBlogQuery query)
        {
            query.Origin = GetOriginFromRequest();
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("GetDetail")]
        [AllowAnonymous]
        public async Task<IActionResult> GetDetail([FromQuery] BlogDetailQuery query)
        {
            query.Origin = GetOriginFromRequest();
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("GetPopular")]
        [AllowAnonymous]
        public async Task<IActionResult> GetPopular([FromQuery] GetPopularBlogQuery query)
        {
            query.Origin = GetOriginFromRequest();
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("ViewCount")]
        [AllowAnonymous]
        public async Task<IActionResult> ViewCount([FromQuery] IncreaseViewCommand query)
        {
            return Ok(await Mediator.Send(query));
        } 
        
        [HttpGet("CategotyCount")]
        [AllowAnonymous]
        public async Task<IActionResult> CategotyCount([FromQuery] CategoryCountQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
    }
}
