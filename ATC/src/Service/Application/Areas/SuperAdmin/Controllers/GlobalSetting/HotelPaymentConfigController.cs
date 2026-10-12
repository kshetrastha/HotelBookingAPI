using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Interface.SuperAdmin.GlobalSetting;
using Application.Interface.SuperAdmin.Hotel.Common;
using Application.Models.SuperAdmin.GlobalSetting.PaymentConfig;
using AutoMapper;
using FormHelper;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.GlobalSetting
{
    public class HotelPaymentConfigController : SuperAdminBaseController
    {
        private readonly IPaymentConfigService _paymentConfig;
        private readonly IHotelUtilitiesService _hotelUtilities;
        private readonly IMapper _mapper;

        public HotelPaymentConfigController(IPaymentConfigService paymentConfig, IHotelUtilitiesService hotelUtilities, IMapper mapper)
        {
            _paymentConfig = paymentConfig;
            _hotelUtilities = hotelUtilities;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var data = await _paymentConfig.GetList(new PaymentConfigPaginationModel());
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> IndexAsync(PaymentConfigPaginationModel model)
        {
            var data = await _paymentConfig.GetList(model);
            return PartialView("_partialPaymentConfigList", data);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var data = new PaymentConfigCreateModel();
            data.HoteList = await _hotelUtilities.GetHotelDropdown(string.Empty);
            data.EBankList = await _hotelUtilities.GetEBankDropdown(string.Empty);
            return PartialView("_partialCreatePaymentConfig", new PaymentConfigCreateModel());
        }

        [HttpPost, FormValidator]
        public async Task<IActionResult> Create(PaymentConfigCreateModel model)
        {
            var response = await _paymentConfig.Create(model);
            return Json(response);
        }

        [HttpGet]
        public async Task<IActionResult> Update(Guid Id)
        {
            var model = await _paymentConfig.Detail(Id);
            model.HoteList = await _hotelUtilities.GetHotelDropdown(string.Empty);
            model.EBankList = await _hotelUtilities.GetEBankDropdown(string.Empty);
            return PartialView("_partialUpdatePaymentConfig", model);
        }

        [HttpPost]
        public async Task<IActionResult> Update(PaymentConfigUpdateModel model)
        {
            var response = await _paymentConfig.Update(model);
            return Json(response);
        }

    }
}
