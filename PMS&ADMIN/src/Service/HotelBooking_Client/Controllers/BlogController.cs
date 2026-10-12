using HotelBooking_Client.Interface.Blog;
using HotelBooking_Client.Models.Blog;
using HotelBooking_Client.Models.Tour;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking_Client.Controllers
{
    public class BlogController : BaseController
    {
        private readonly IBlogService _blogService;

        public BlogController(IBlogService blogService)
        {
            _blogService = blogService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(BlogPaginationModel query)
        {
            var data = await _blogService.GetAll(query);
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> IndexAsync(BlogPaginationModel query)
        {
            var model = await _blogService.GetAll(query);
            return PartialView("_partialBlogList", model);
        }

        [HttpGet]
        public async Task<IActionResult> GetPopular()
        {
            var data = await _blogService.GetPopular();
            return PartialView(data);
        }

        [HttpGet]
        public async Task<IActionResult> Detail(Guid Id)
        {
            var model = await _blogService.GetDetail(Id);
            await _blogService.ViewCount(Id);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> CategoryCount()
        {
            var model = await _blogService.CategoryCount();
            return PartialView(model);
        }
    }
}
