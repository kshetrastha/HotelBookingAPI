using hotelBooking.Application.Features.PackageMaster.Command.CreateCategory;
using hotelBooking.Application.Features.PackageMaster.Command.DeleteCategory;
using hotelBooking.Application.Features.PackageMaster.Command.UpdateCategory;
using hotelBooking.Application.Features.PackageMaster.Queries.CategoryDetail;
using hotelBooking.Application.Features.PackageMaster.Queries.CategoryDropdown;
using hotelBooking.Application.Features.PackageMaster.Queries.CategoryList;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.PackageMaster;
[Route("api/Master/[controller]")]
[Authorize]
public class CategoryController : BaseController
{
    [HttpPost("Create")]
    [MustHavePermission(DefaultActions.Create, DefaultResource.Master)]
    public async Task<IActionResult> Create([FromBody] CreateCategoryCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("Detail")]
    [MustHavePermission(DefaultActions.View, DefaultResource.Master)]
    public async Task<IActionResult> GetDetail([FromQuery] CategoryDetailQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpPut("Update")]
    [MustHavePermission(DefaultActions.Update, DefaultResource.Master)]
    public async Task<IActionResult> Update([FromBody] UpdateCategoryCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpDelete("Delete")]
    [MustHavePermission(DefaultActions.Delete, DefaultResource.Master)]
    public async Task<IActionResult> Delete([FromQuery] DeleteCategoryCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpPost("GetList")]
    [MustHavePermission(DefaultActions.View, DefaultResource.Master)]
    public async Task<IActionResult> GetList([FromBody] CategoryListQuery command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("GetDropdown")]
    public async Task<IActionResult> GetDropdownList([FromQuery] CategoryDropdownQuery query)
    {
        return Ok(await Mediator.Send(query));
    }
}
