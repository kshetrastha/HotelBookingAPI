using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Hotel;
using Application.Models.SuperAdmin.Hotel.ContactPerson;
using FormHelper;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Hotel
{
    public class ContactPersonController : SuperAdminBaseController
    {
        private readonly IHotelService _hotelService;
        private readonly IContactPersonService _contactPersonService;

        public ContactPersonController(IContactPersonService contactPersonService, IHotelService hotelService)
        {
            _contactPersonService = contactPersonService;
            _hotelService = hotelService;
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.HotelContactPerson)]
        public async Task<IActionResult> Index(Guid hotelId)
        {
            var data = await _hotelService.GetDetail(hotelId);
            return View(data);
        }

        [HasPermission(DefaultActions.View, DefaultResource.HotelContactPerson)]
        public async Task<IActionResult> GetList(Guid hotelId)
        {
            ContactPersonPaginationModel model = new ContactPersonPaginationModel() { HotelId = hotelId };
            model = await _contactPersonService.GetList(model);
            return PartialView("_partialContactPersonList", model);
        }

        [HttpPost]
        public async Task<IActionResult> GetList(ContactPersonPaginationModel model)
        {
            model = await _contactPersonService.GetList(model);
            return PartialView("_partialDataList", model);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Create, DefaultResource.HotelContactPerson)]
        public async Task<IActionResult> Create(Guid hotelId)
        {
            ContactPersonCreateModel model = new ContactPersonCreateModel();
            model.ContactList = await _contactPersonService.GetDropdown();
            model.HotelDetailsId = hotelId;
            return PartialView("_partialCreateContactPerson", model);
        }

        [HttpPost, FormValidator]
        public async Task<IActionResult> Create(ContactPersonCreateModel model)
        {
            var response = await _contactPersonService.Create(model);
            return Json(response);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Update, DefaultResource.HotelContactPerson)]
        public async Task<IActionResult> Update(Guid ContactPersonId)
        {
            ContactPersonUpdateModel model = await _contactPersonService.GetDetail(ContactPersonId);
            model.ContactList = await _contactPersonService.GetDropdown();
            return PartialView("_partialUpdateContactPerson", model);
        }

        [HttpPost, FormValidator]
        public async Task<IActionResult> Update(ContactPersonUpdateModel model)
        {
            var response = await _contactPersonService.Update(model);
            return Json(response);
        }

        [HasPermission(DefaultActions.Delete, DefaultResource.HotelContactPerson)]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var response = await _contactPersonService.Delete(Id);
            return Json(response);
        }
    }
}
