using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Master;
using Application.Models.SuperAdmin.Master.MealType;
using Application.Models.SuperAdmin.Master.Property;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace Application.Areas.SuperAdmin.Controllers.Master
{
    public class MealTypeController : SuperAdminBaseController
    {
        private readonly IMealTypeService _mealTypeService;
        public MealTypeController(IMealTypeService mealTypeService)
        {
            _mealTypeService = mealTypeService;
        }

        [HttpGet]
        [HasPermission(DefaultActions.View, DefaultResource.Master)]
        public async  Task<IActionResult> Index()
        {
            var data = await _mealTypeService.GetAllMealType(new MealTypePaginationModel());
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> IndexAsync(MealTypePaginationModel model)
        {
            var data = await _mealTypeService.GetAllMealType(model);
            return PartialView("_partialMealTypeList", data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Create, DefaultResource.Master)]
        public async Task<IActionResult> Create()
        {
            return PartialView("_partialCreateMealType" ,new MealTypeCreateModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(MealTypeCreateModel model)
        {
            var data = await _mealTypeService.Create(model);
            return Json( data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Update, DefaultResource.Master)]
        public async Task<IActionResult> GetDetail( Guid Id)
        {
            var data = await _mealTypeService.GetDetail(Id);
            return PartialView("_partialUpdateMealType", data);
        }

        [HttpPost]
        public async Task<IActionResult> Update(MealTypeUpdateModel model)
        {
            var data = await _mealTypeService.Update(model);
            return Json(data);
        }

        [HttpDelete]
        [HasPermission(DefaultActions.Delete, DefaultResource.Master)]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var data = await _mealTypeService.Delete(Id);
            return Json(data);
        }
    }
}
