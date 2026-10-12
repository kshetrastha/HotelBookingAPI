using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Interface.SuperAdmin.Hotel;
using Microsoft.AspNetCore.Mvc;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.HotelModel;
using FormHelper;
using Application.Authorization;
using Application.Constants;
using Application.Models.SuperAdmin.Hotel.HotelPayment;

namespace Application.Areas.SuperAdmin.Controllers.Hotel
{
    public class HotelConfigurationController : SuperAdminBaseController
    {
        private readonly IHotelService _hotelService;

        public HotelConfigurationController(IHotelService hotelService)
        {
            _hotelService = hotelService;
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.HotelConfiguration)]
        public async Task<IActionResult> Index(Guid hotelId)
        {
            HotelNameConfigurationModel model = new();
            var data = await _hotelService.GetName(hotelId);
            model.HotelName = data.HotelName;
            model.HotelId = data.HotelId;
            model.ConfigDetail = await _hotelService.GetConfiguration(hotelId);
            return View(model);
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.HotelConfiguration)]
        public async Task<IActionResult> GetConfiguration(Guid hotelId)
        {
            var data = await _hotelService.GetConfiguration(hotelId);
            return View("_partialConfigurationDetail", data);
        }

        [HttpPost, FormValidator]
        [HasPermission(DefaultActions.Update, DefaultResource.HotelConfiguration)]
        public async Task<IActionResult> CreateConfig(HotelConfigurationCreateModel model)
        {
            ResponseModel<string> response = await _hotelService.Create(model);
            return Json(response);
        }

        [HttpPost, FormValidator]
        [HasPermission(DefaultActions.Update, DefaultResource.HotelConfiguration)]
        public async Task<IActionResult> UpdateConfig(HotelConfigurationUpdateModel model)
        {
            ResponseModel<string> response = await _hotelService.Update(model);
            return Json(response);
        }

        [HttpDelete]
        [HasPermission(DefaultActions.Delete, DefaultResource.HotelConfiguration)]
        public async Task<IActionResult> DeleteConfig(Guid Id)
        {
            var data = await _hotelService.DeleteConfig(Id);
            return Json(data);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteChildConfig(Guid Id)
        {
            var data = await _hotelService.DeleteChildConfig(Id);
            return Json(data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.HotelConfiguration)]
        public async Task<IActionResult> Payment(Guid hotelId)
        {
            HotelNamePaymentModel model = new();
            var data = await _hotelService.GetName(hotelId);
            model.HotelName = data.HotelName;
            model.HotelId = data.HotelId;
            model.PaymentConfig = await _hotelService.GetPayment(hotelId);
            return View(model);
        }

        [HttpPost, FormValidator]
        [HasPermission(DefaultActions.Update, DefaultResource.HotelConfiguration)]
        public async Task<IActionResult> Payment(HotelPaymentConfigModel model)
        {
            var response = await _hotelService.UpdatePayment(model);
            return Json(response);
        }
    }
}
