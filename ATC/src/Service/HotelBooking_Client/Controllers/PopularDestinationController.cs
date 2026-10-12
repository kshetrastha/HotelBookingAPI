using HotelBooking_Client.Interface.Destination;
using HotelBooking_Client.Models.Destination;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking_Client.Controllers
{
    public class PopularDestinationController : BaseController
    {
        private readonly IPopDestinService _popDestinService;

        public PopularDestinationController(IPopDestinService popDestinService)
        {
            _popDestinService = popDestinService;
        }

        public async Task<IActionResult> Detail(Guid Id)
        {
            var model = await _popDestinService.GetDetail(Id);
            return View(model);
        }

        public async Task<IActionResult> DestRecommendation(Guid? Id)
        {
            var model = await _popDestinService.GetAll(new PopularDestinationPaginationModel()
            {
                Id = Id
            });
            return PartialView(model);
        }

        public async Task<IActionResult> TopDestination()
        {
            var data = await _popDestinService.TopDestination();
            return PartialView(data);
        }

    }
}
