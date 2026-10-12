using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Hotel;
using Application.Interface.SuperAdmin.Hotel.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.HotelModel;
using Application.Models.SuperAdmin.Hotel.SelfBooking;
using Application.Models.SuperAdmin.Master.PhotoCategory;
using AutoMapper;
using FormHelper;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Hotel
{
    public class HotelController : SuperAdminBaseController
    {
        private readonly IHotelService _hotelService;
        private readonly IHotelUtilitiesService _hotelUtilities;
        private readonly IMapper _mapper;
        private readonly ISelfBookingService _bookingService;

        public HotelController(IHotelService hotelService, IHotelUtilitiesService hotelUtilities, IMapper mapper, ISelfBookingService bookingService)
        {
            _hotelService = hotelService;
            _hotelUtilities = hotelUtilities;
            _mapper = mapper;
            _bookingService = bookingService;
        }

        [HasPermission(DefaultActions.View, DefaultResource.Hotel)]
        public async Task<IActionResult> Index()
        {
            var data = await _hotelService.GetAll(new HotelDetailPaginationModel());
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> IndexAsync(HotelDetailPaginationModel data)
        {
            data = await _hotelService.GetAll(data);
            return PartialView("_partialHotelList", data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Create, DefaultResource.Hotel)]
        public async Task<IActionResult> Create()
        {
            var model = new HotelCreateModel();
            model.ParentHoteList = await _hotelUtilities.GetHotelChainDropdown(String.Empty);
            model.HotelSubChainList = await _hotelUtilities.GetHotelSubChainDropdown(String.Empty);
            model.PropertyList = await _hotelUtilities.GetPropertyDropdown();
            return PartialView("_partialCreateHotel", model);
        }

        [HttpPost, FormValidator]
        public async Task<IActionResult> Create(HotelCreateModel model)
        {
            var response = await _hotelService.Create(model);
            return Json(response);
        }

        [HttpGet]
        public async Task<IActionResult> HotelChainDropdown(string keyword)
        {
            var ParentList = await _hotelUtilities.GetHotelChainDropdown(keyword);
            return Json(ParentList);
        }

        [HttpGet]
        public async Task<IActionResult> HotelDropdown(string keyword)
        {
            var ParentList = await _hotelUtilities.GetHotelDropdown(keyword);
            return Json(ParentList);
        }

        [HttpGet]
        public async Task<IActionResult> HotelSubChainDropdown(string keyword)
        {
            var ParentList = await _hotelUtilities.GetHotelSubChainDropdown(keyword);
            return Json(ParentList);
        }

        [HttpDelete]
        [HasPermission(DefaultActions.Delete, DefaultResource.Hotel)]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var data = await _hotelService.Delete(Id);
            return Json(data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Update, DefaultResource.Hotel)]
        public async Task<IActionResult> Edit(Guid hotelId)
        {
            var data = await _hotelService.GetDetail(hotelId);
            data.ParentList = await _hotelUtilities.GetHotelChainDropdown(String.Empty);
            data.HotelSubChainList = await _hotelUtilities.GetHotelSubChainDropdown(String.Empty);
            data.PropertyList = await _hotelUtilities.GetPropertyDropdown();
            return View(data);
        }

        [HttpPost, FormValidator]
        [HasPermission(DefaultActions.Update, DefaultResource.Hotel)]

        public async Task<IActionResult> Edit(HotelUpdateModel model)
        {
            var data = await _hotelService.Update(model);
            return Json(data);
        }

        [HttpPost]
        public async Task<ResponseModel<string>> UpdateStatus(Guid Id, bool IsActive)
        {
            var response = await _hotelService.UpdateStatus(Id, IsActive);
            return response;
        }

        #region Hotel Photos
        [HasPermission(DefaultActions.View, DefaultResource.HotelPhotos)]
        public async Task<IActionResult> HotelPhotos(Guid hotelId)
        {
            PhotoCategoryDetailsViewModel model = new PhotoCategoryDetailsViewModel();
            model.HotelId = hotelId;
            model.HotelPhotoList = await _hotelService.GetAllPhotoCategory();
            if (model.HotelPhotoList.Any())
            {
                var fileTypeId = model.HotelPhotoList?.FirstOrDefault().Value;
                var data = await _hotelService.GetImageByCategoryId(hotelId, new Guid(fileTypeId));
                model.fileList = data.Data;
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> GetImageById(Guid Id, Guid CategoryId)
        {
            var response = await _hotelService.GetImageByCategoryId(Id, CategoryId);
            return PartialView("_partialImagePreview", response.Data);
        }

        [HttpPost]
        [HasPermission(DefaultActions.Update, DefaultResource.HotelPhotos)]
        public async Task<IActionResult> UploadImage(Guid Id, Guid FileTypeId, List<IFormFile>? Files, List<Guid>? DeletedFile)
        {
            if (DeletedFile is not null && DeletedFile.Any())
            {
                var data = await DeleteImagesById(DeletedFile);
                if (Files is null || !Files.Any())
                {
                    return Json(data);
                }
            };

            var model = new FileUploadModel()
            {
                FileLocation = $"Hotel/{Id}/{FileTypeId}",
                Files = Files
            };
            var response = await _hotelService.ImageUpload(model);
            if (response.Data != null && response.Succeeded == true)
            {
                var FilesIds = new SaveImageIdsModel()
                {
                    FileIds = response.Data,
                    Id = Id,
                    FileTypeId = FileTypeId
                };
                var result = await _hotelService.UpLoadHotelImage(FilesIds);
                return Json(result);
            }
            return Json(response);
        }

        [HttpPost]
        [HasPermission(DefaultActions.Delete, DefaultResource.HotelPhotos)]
        public async Task<ResponseModel<string>> DeleteImagesById(List<Guid> DeletedFile)
        {
            var response = await _hotelService.DeleteImagesById(DeletedFile);
            return response;
        }


        #endregion

        #region Self Booking
        [HttpGet]
        public async Task<IActionResult> Booking(Guid hotelId)
        {
            BasicHotelSearchModel searchModal = new();
            searchModal.HotelId = hotelId;
            var modal = await _bookingService.GetDetail(searchModal);
            return View(modal);
        }

        [HttpPost]
        public async Task<IActionResult> Booking(BasicHotelSearchModel data)
        {
            var modal = await _bookingService.GetDetail(data);
            return PartialView("_partialBookingAvailable", modal);
        }

        [HttpPost]
        public IActionResult GetTotal(SelfBookingCheckoutModel model)
        {
            return PartialView("_partialBookingTotal", model);
        }

        [HttpPost]
        public IActionResult BookNow(SelfBookingCheckoutModel model)
        {
            return PartialView("_partialBookNow", model);
        }

        [HttpPost, FormValidator]
        public async Task<IActionResult> CreateBooking(SelfBookingCheckoutModel model)
        {
            var response = await _bookingService.CreateBooking(model);
            return Json(response);
        }

        #endregion
    }
}
