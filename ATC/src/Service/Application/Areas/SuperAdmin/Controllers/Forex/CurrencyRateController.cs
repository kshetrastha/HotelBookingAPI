using Application.Controllers.Common;
using Application.Interface.Region;
using Application.Interface.SuperAdmin.Forex;
using Application.Models.SuperAdmin.Forex;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Application.Areas.SuperAdmin.Controllers.Forex
{
    [Area("SuperAdmin")]
    public class CurrencyRateController : BaseController
    {
        private readonly ICurrencyRateService _currencyRateService;
        private readonly IRegionService _regionService;

        public CurrencyRateController(ICurrencyRateService currencyRateService, IRegionService regionService)
        {
            _currencyRateService = currencyRateService;
            _regionService = regionService;
        }

        public async Task<IActionResult> Index()
        {
            var model = new CurrencyRatePaginationModel
            {
                PaginationSetting = new Models.Common.PaginationModel
                {
                    PageNum = 1,
                    PageSize = int.MaxValue
                }
            };
            var data = await _currencyRateService.GetAll(model);
            return View(data);
        }
        public async Task<IActionResult> Create()
        {
            return View(new CreateCurrencyRateDto()
            {
                Country = await _regionService.GetCountriesDropdown(string.Empty,null)
            });
        }
        [HttpPost]
        public async Task<IActionResult> Create(CurrencyRateDto Model)
        {
            var data = await _currencyRateService.Create(Model);
            return Json(data);
        }
        public async Task<IActionResult> Update(Guid Id)
        {
            var data = await _currencyRateService.GetById(Id);
            var model = new UpdateCurrencyRateDto {
                Country = await _regionService.GetCountriesDropdown(string.Empty, data.CountryId),
                Id = data.Id,
                CountryId = data.CountryId,
                Currency = data.Currency,
                IsActive = data.IsActive,
                Rate = data.Rate,

            };

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateCurrencyRateDto  Model)
        {
            var data = await _currencyRateService.Update(Model);
            return Json(data);
        }
    }
}
