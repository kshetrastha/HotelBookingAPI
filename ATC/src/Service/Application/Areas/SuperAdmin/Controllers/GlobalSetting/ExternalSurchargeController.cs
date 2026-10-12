using Application.Authorization;
using Application.Constants;
using Application.Enum;
using Application.Helpers;
using Application.Interface.SuperAdmin.HotelRate;
using Application.Models.Common;
using Application.Models.SuperAdmin.Blog;
using Application.Models.SuperAdmin.ExternalHotelSurcharges;
using Application.Models.SuperAdmin.HotelRate.Surcharge;
using Elfie.Serialization;
using FormHelper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Xml.Linq;

namespace Application.Areas.SuperAdmin.Controllers.GlobalSetting
{
    [Area("SuperAdmin")]
    public class ExternalSurchargeController : Controller
    {
        private readonly ISurChargeService _surChargeService;

        public ExternalSurchargeController(ISurChargeService surChargeService)
        {
            _surChargeService = surChargeService;
        }
        public async Task<IActionResult> Index()
        {
            var data = await _surChargeService.getAllExternalSurcharge(new SurchargePaginationModel());
            return View(data);
        }

        [HttpPost]
        //[HasPermission(DefaultActions.View, DefaultResource.Blog)]
        public async Task<IActionResult> IndexAsync(SurchargePaginationModel model)
        {
            var data = await _surChargeService.getAllExternalSurcharge(model);
            return PartialView("_partialList", data);
        }

        public async Task<IActionResult> Create()
        {
            var model = new CreateExternalSurchargeModel();
            model.RoomTypeList = EnumHelper.ToSelectList<TravelPrologueRoomCategoryEnum>();
            model.SurchargeTypeList = await _surChargeService.GetSurchargeDropdown();
            model.StartDate = DateOnly.FromDateTime(DateTime.Now);
            model.EndDate = DateOnly.FromDateTime(DateTime.Now.AddDays(7));
            return View(model);
        }

        [HttpPost, FormValidator]
        public async Task<IActionResult> Create(CreateExternalSurchargeModel model)
        {
            ResponseModel<string> response = new ResponseModel<string>() { Succeeded = false, Message = "No data created!. Select at least one room type" };
            //model.HotelRoomTypeIds = JsonConvert.DeserializeObject<List<Guid>>(model.SelectedRoomTypes);
            if (model.ChargeFor == ChargeFor.Child)
                model.IsChild = true;
            if (model.HotelRoomTypeIds != null && model.HotelRoomTypeIds.Any())
            {
                response = await _surChargeService.CreateExternalSurcharge(model);
                return Json(response);
            }

            else
            {
                return Json(response);
            }

        }
        [HttpPost, FormValidator]
        public async Task<IActionResult> Update(UpdateExternalSurchargeModel model)
        {
            ResponseModel<string> response = new ResponseModel<string>() { Succeeded = false, Message = "No data created!. Select at least one room type" };
            //model.HotelRoomTypeIds = JsonConvert.DeserializeObject<List<Guid>>(model.SelectedRoomTypes);
            if (model.ChargeFor == ChargeFor.Child)
                model.IsChild = true;
            response = await _surChargeService.UpdateExternalSurcharge(model);

            return Json(response);            

        }

        public async Task<IActionResult> Update(Guid Id)
        {
            var model = new UpdateExternalSurchargeModel();

            model.SurchargeTypeList = await _surChargeService.GetSurchargeDropdown();

            var data = (await _surChargeService.GetExternalSurchargeDetail(Id)).Data;

            model.Id = data.Id;
            model.RoomCategory = data.RoomCategory;
            model.Name = data.Name;
            model.StartDate = data.StartDate;
            model.EndDate = data.EndDate;
            model.SelectedDays = data.SelectedDays;
            model.Amount = data.Amount;
            model.IsAmountPercentage = data.IsAmountPercentage;
            model.SurChargeTypeId = data.SurChargeTypeId;
            model.Source = data.Source;
            model.IsActive = data.IsActive;
            model.IsDeleted = data.isDeleted;
            model.SurchargeId = data.SurchargeId;
            return View(model);
        }
    }
}
