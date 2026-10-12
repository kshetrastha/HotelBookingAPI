using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Interface.SuperAdmin.Hotel;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Application.Models.SuperAdmin.Hotel.CountryGroup;
using Application.Authorization;
using Application.Constants;

namespace Application.Areas.SuperAdmin.Controllers.Hotel
{
    public class CountryGroupController : SuperAdminBaseController
    {
        private readonly ICountryGroupServicecs _countryGroupService;
        private readonly IHotelService _hotelService;

        private readonly IMapper _mapper;

        public CountryGroupController(ICountryGroupServicecs countryGroupService, IHotelService hotelService, IMapper mapper)
        {
            _countryGroupService = countryGroupService;
            _hotelService = hotelService;
            _mapper = mapper;
        }

        [HasPermission(DefaultActions.View, DefaultResource.CountryGroup)]
        public async Task<IActionResult> Index(Guid hotelId)
        {
            HotelCountryGroupModal model = new();
            model.GroupData.HotelDetailsId = hotelId;
            var data = await _hotelService.GetName(hotelId);
            model.HotelId = data.HotelId;
            model.HotelName = data.HotelName;
            model.GroupData = await _countryGroupService.GetList(model.GroupData);
            return View(model);
        }

        [HasPermission(DefaultActions.View, DefaultResource.CountryGroup)]
        public async Task<IActionResult> GetList(Guid hotelId)
        {
            CountryGroupPaginationModel model = new CountryGroupPaginationModel();
            model.HotelDetailsId = hotelId;
            var data = await _countryGroupService.GetList(model);
            return PartialView("_partialCountryGroup", data);

        }


        [HttpGet]
        [HasPermission(DefaultActions.Create, DefaultResource.CountryGroup)]
        public async Task<IActionResult> Create(Guid hotelId)
        {
            CountryGroupCreateModel model = new CountryGroupCreateModel();
            model.HotelDetailsId = hotelId;
            model.CountryList = await _countryGroupService.GetCountryDropdown();
            return PartialView("_partialCreateCountryGroup", model);
        }


        [HttpPost]
        [HasPermission(DefaultActions.Create, DefaultResource.CountryGroup)]
        public async Task<IActionResult> Create(CountryGroupCreateModel model)
        {
            if (model.CountryId.Any())
            {
                foreach (var countryId in model.CountryId)
                {
                    var countryGroup = new CountryWiseGroupDto
                    {
                        CountryId = countryId,
                    };
                    model.CountryWiseGroup.Add(countryGroup);
                }
            }
            var data = await _countryGroupService.Create(model);
            return Json(data);
        }


        [HasPermission(DefaultActions.Update, DefaultResource.CountryGroup)]
        public async Task<IActionResult> GetDetail(Guid GroupNameId, Guid hotelId)
        {
            var data = await _countryGroupService.GetDetail(GroupNameId);
            data.CountryList = await _countryGroupService.GetCountryDropdown();
            data.HotelDetailsId = hotelId;
            var updateDto = new UpdateCountryGroupDto
            {
                Id = data.Id,
                Name = data.Name,
                Description = data.Description,
                CountryWiseGroup = data.CountryWiseGroup.Select(c => new UpdateCountryWiseGroup
                {
                    Id = c.Id,
                    CountryId = c.CountryId,
                    CountryName = c.CountryName,

                }).ToList(),
                CountryId = data.CountryId,
                HotelDetailsId = data.HotelDetailsId,
                CountryList = data.CountryList,
            };
            return View("_partialUpdateCountryGroup", updateDto);


        }


        [HasPermission(DefaultActions.Update, DefaultResource.CountryGroup)]
        public async Task<IActionResult> Update(UpdateCountryGroupDto model)
        {
            var deletedDataIds = model.CountryWiseGroup.Where(c => !model.CountryId.Contains(c.CountryId)).Select(x => x.Id).ToList();

            // Set IsDeleted to true for items in model.CountryWiseGroup where their Id matches the deletedDataIds
            foreach (var countryGroup in model.CountryWiseGroup.Where(c => deletedDataIds.Contains(c.Id)))
            {
                countryGroup.IsDeleted = true;
            }

            var newCountryIds = model.CountryId.Except(model.CountryWiseGroup.Select(c => c.CountryId));
            // Add new country groups
            foreach (var countryId in newCountryIds)
            {
                model.CountryWiseGroup.Add(new UpdateCountryWiseGroup
                {
                    CountryId = countryId
                });
            }
            var data = await _countryGroupService.Update(model);
            return Json(data);
        }


    }
}
