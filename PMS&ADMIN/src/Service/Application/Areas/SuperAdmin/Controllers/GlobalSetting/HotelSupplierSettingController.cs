using Application.Helpers;
using Application.Interface.SuperAdmin.GlobalSetting;
using Application.Models.Common;
using Application.Models.SuperAdmin.GlobalSetting.HotelSupplierSetting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;

namespace Application.Areas.SuperAdmin.Controllers.GlobalSetting
{
    [Area("SuperAdmin")]
    [Authorize]
    public class HotelSupplierSettingController : Controller
    {
        private readonly IHotelSupplierService _hotelService;
        public HotelSupplierSettingController(IHotelSupplierService hotelService)
        {
            _hotelService = hotelService;
        }
        public async Task<IActionResult> Index()
        {
            var model = new HotelSupplierSettingsModel();

            var data = await _hotelService.GetAllAsync();
            model.DataList = data;
            return View(model);
        }
        public async Task<IActionResult> Create()
        {
            var model = new HotelSupplierSettingDto();
            return View(model);
        }
        public async Task<IActionResult> Update(Guid Id)
        {
            var model = await _hotelService.GetById(Id);

            return View("Create", model);
        }
        [HttpPost]
        public async Task<IActionResult> Create(HotelSupplierSettingDto model)
        {
            var data = await _hotelService.CreateUpdate(model);
            return Json(data);
        }

        public async Task<IActionResult> AddHotels(Guid Id)
        {
            var data = await _hotelService.GetById(Id);
            var model = new InternalHotelListModel()
            {
                HotelSupplierSettingsId = data.Id,
                SupplierName = data.SupplierName
            };
            return PartialView(model);
        }
        [HttpPost]
        public async Task<IActionResult> AddHotels(InternalHotelListModel model)
        {
            if (model.InternalHotels ==null )
            {
                model.InternalHotels = new();
            }
            if (model.HotelFile != null)
            {
                var data = ExcelHelper.ReadExcelForInteralHotelList(model.HotelFile);
                if (data.Succeeded && data.Data.Count > 0)
                {
                    model.InternalHotels .AddRange(data.Data);
                }
            }
            else if(model.InternalHotels.Count==0)
            {
                return Json(new ResponseModel<string>()
                {
                    Succeeded = false,
                    Message = "Please upload a file or add hotels manually.",
                    Errors = new string[] { "No hotel data provided." }
                });
            }

                var resp = await _hotelService.AddHotel(model);
            return Json(resp);




        }
        public async Task<IActionResult> ViewHotels(string Id)
        {
            var response = await _hotelService.GetHotelList(Id);
            return PartialView(response.Data);
        }
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(ToggleStatusModel model)
        {
            var resp = await _hotelService.ChangeStatus(model);
            return Json(resp);
        }
    }
}
