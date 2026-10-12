using Application.Areas.SuperAdmin.Controllers.Common;
using Application.Authorization;
using Application.Constants;
using Application.Interface.SuperAdmin.Master;
using Application.Models.SuperAdmin.Master.BoardBasis;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Master
{
    public class BoardBasisController : SuperAdminBaseController
    {
        private readonly IBoardBasisService _boardBasisService;
        public BoardBasisController(IBoardBasisService boardBasisService)
        {
            _boardBasisService = boardBasisService;
        }

        [HasPermission(DefaultActions.View, DefaultResource.Master)]
        public async Task<IActionResult> Index()
        {
            var data = await _boardBasisService.GetAll(new BoardBasisPaginationModel());
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> IndexAsync(BoardBasisPaginationModel model)
        {
            var data = await _boardBasisService.GetAll(model);
            return PartialView("_partialBoardBasisList", data);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Create, DefaultResource.Master)]
        public async Task<IActionResult> Create()
        {
            return PartialView("_partialCreateBoardBasis", new BoardBasisCreateModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(BoardBasisCreateModel model)
        {
            var response = await _boardBasisService.Create(model);
            return Json(response);
        }

        [HttpGet]
        [HasPermission(DefaultActions.Update, DefaultResource.Master)]
        public async Task<IActionResult> GetDetail(Guid Id)
        {
            var data = await _boardBasisService.GetById(Id);
            return PartialView("_partialUpdateBoardBasis", data);
        }

        [HttpPost]
        public async Task<IActionResult> Update(BoardBasisUpdateModel model)
        {
            var response = await _boardBasisService.Update(model);
            return Json(response);
        }

        [HttpDelete]
        [HasPermission(DefaultActions.Delete, DefaultResource.Master)]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var data = await _boardBasisService.Delete(Id);
            return Json(data);
        }
    }
}
