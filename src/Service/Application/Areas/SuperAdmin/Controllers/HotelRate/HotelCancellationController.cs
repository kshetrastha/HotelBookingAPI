using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Areas.SuperAdmin.Model.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Hotel;
using Application.Interface.SuperAdmin.HotelRate;
using Application.Interface.SuperAdmin.HotelRoom;
using Application.Models.Common;
using Application.Models.SuperAdmin.HotelRate.Cancellation;
using Application.Models.SuperAdmin.HotelRate.RatePlan;
using AutoMapper;
using FormHelper;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Reflection;

namespace Application.Areas.SuperAdmin.Controllers.HotelRate
{
    public class HotelCancellationController : SuperAdminBaseController
    {
        private readonly IInventoryService _inventoryService;
        private readonly IHotelRateService _hotelRateService;
        private readonly IHotelCancellationService _hotelCancellationService;
        private readonly IHotelService _hotelService;

        private readonly IMapper _mapper;
        public HotelCancellationController(IInventoryService inventoryService, IHotelRateService hotelRateService, IHotelCancellationService hotelCancellationService, IHotelService hotelService, IMapper mapper)
        {
            _inventoryService = inventoryService;
            _hotelRateService = hotelRateService;
            _hotelCancellationService = hotelCancellationService;
            _hotelService = hotelService;
            _mapper = mapper;
        }

        [HasPermission(DefaultActions.View, DefaultResource.RateCancellation)]
        public async Task<IActionResult> Index(Guid hotelId, Guid ratePlanId)
        {
            HotelRateCommonModal data = new();
            var hotelDetail = await _hotelService.GetDetail(hotelId);
            data.Id = hotelDetail.Id;
            data.Name = hotelDetail.Name;
            data.RatePlanId = ratePlanId;
            data.RoomTypeList = await _hotelRateService.GetList(hotelId);
            return View(data);
        }
        [HasPermission(DefaultActions.Create, DefaultResource.RateCancellation)]

        public async Task<IActionResult> Create(Guid hotelId, Guid ratePlanId)
        {
            CreateHotelCancellationModel model = new CreateHotelCancellationModel();
            var data = await _hotelRateService.GetDetail(ratePlanId);
            model.RoomTypeLIst = await _hotelCancellationService.GetRoomTypeList(hotelId);
            model.PolicyTypeList = await _hotelCancellationService.GetPolicyList();
            model.RatePlanId = data.Id;
            model.StartDate = data.StartDate;
            model.EndDate = data.EndDate;
            return PartialView("_partialHotelCancellationAddUpdate", model);
        }
        [HttpPost, FormValidator]
        [HasPermission(DefaultActions.Create, DefaultResource.RateCancellation)]

        public async Task<IActionResult> Create(CreateHotelCancellationModel model)
        {
            var data = await _hotelCancellationService.Create(model);
            return Json(data);
        }
        public async Task<IActionResult> GetCancellationList(Guid ratePlanId)
        {
            var data = await _hotelCancellationService.GetAllList(ratePlanId);
            return PartialView("_partialHotelCancellationList", data.Data);
        }
        public async Task<IActionResult> EditCancellation(Guid Id, Guid hotelId)
        {

            var data = await _hotelCancellationService.GetDetailById(Id);
            data.RoomTypeList = await _hotelCancellationService.GetRoomTypeList(hotelId);
            data.PolicyTypeList = await _hotelCancellationService.GetPolicyList();
            return PartialView("_partialHotelCancellationEdit", data);
        }
        [HttpPost, FormValidator]
        [HasPermission(DefaultActions.Update, DefaultResource.RateCancellation)]
        public async Task<IActionResult> Update(HotelCancellationUpdateModel model)
        {
            var data = await _hotelCancellationService.Update(model);
            return Json(data);
        }
        [HasPermission(DefaultActions.Delete, DefaultResource.RateCancellation)]

        public async Task<IActionResult> Delete(Guid Id)
        {
            var data = await _hotelCancellationService.Delete(Id);
            return Json(data);
        }
        [HasPermission(DefaultActions.Update, DefaultResource.RateCancellation)]

        public async Task<IActionResult> EditSelected(Guid hotelId, string selelctedIds)
        {
            List<Guid> Ids = JsonConvert.DeserializeObject<List<Guid>>(selelctedIds);
            var data = await _hotelCancellationService.GetDetailListById(Ids);
            var roomTypeList = await _hotelCancellationService.GetRoomTypeList(hotelId);
            var policyTypeList = await _hotelCancellationService.GetPolicyList();
            data.ForEach(x =>
            {
                x.PolicyTypeList = policyTypeList;
                x.RoomTypeList = roomTypeList;
            });

            return PartialView("_partialHotelCancellationEditSelected", data);
        }
        [HttpPost]
        [HasPermission(DefaultActions.Update, DefaultResource.RateCancellation)]
        public async Task<IActionResult> UpdateList(HotelCancellationSelectedUpdateModel model)
        {
            ResponseModel<string> response = new ResponseModel<string>() { Succeeded = false, Message = "No data updated!. Selecte at leat one room type" };
            if (model.HotelRoomTypeIds.Any())
                response = await _hotelCancellationService.UpdateList(model);
            return Json(response);
        }
        public async Task<IActionResult> OverrideCancellation(Guid Id, Guid hotelId)
        {
            var data = await _hotelCancellationService.GetDetailById(Id);
            data.RoomTypeList = await _hotelCancellationService.GetRoomTypeList(hotelId);
            data.PolicyTypeList = await _hotelCancellationService.GetPolicyList();
            return PartialView("_partialHotelCancellationOverride", data);
        }
        [HttpPost]
        public async Task<IActionResult> OverrideCancellation(OverrideCancellationModel model)
        {
            model.Name = model.PolicyName;
            var data = await _hotelCancellationService.OverrideCancellationUpdate(model);
            return Json(data);
        }
        public async Task<IActionResult> CheckCancelltionPolicy(Guid PolicyId)
        {
            ResponseModel<HotelCancellationDetailModel> response = new ResponseModel<HotelCancellationDetailModel>();
            response = await _hotelCancellationService.CheckPolicy(PolicyId);
            if (response.Succeeded && response.Data != null)
            {
                response.Message = "This Policy Type is already added.";
                response.Succeeded = true;
            }
            else
                response.Succeeded = false;
            return Json(response);
        }
    }
}
