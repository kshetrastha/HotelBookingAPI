using hotelBooking.Application.Features.PackageMaster.Command.CreateSubCategory;
using hotelBooking.Application.Features.PackageMaster.Command.DeleteSubCategory;
using hotelBooking.Application.Features.PackageMaster.Command.UpdateSubCategory;
using hotelBooking.Application.Features.PackageMaster.Queries.CategoryDropdown;
using hotelBooking.Application.Features.PackageMaster.Queries.SubCategoryDetail;
using hotelBooking.Application.Features.PackageMaster.Queries.SubCategoryDropdown;
using hotelBooking.Application.Features.PackageMaster.Queries.SubCategoryList;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.PackageMaster;

[Route("api/Master/[controller]")]
[Authorize]
public class SubCategoryController : BaseController
{
    [HttpPost("Create")]
    [MustHavePermission(DefaultActions.Create, DefaultResource.Master)]
    public async Task<IActionResult> Create([FromBody] CreateSubCategoryCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("Detail")]
    [MustHavePermission(DefaultActions.View, DefaultResource.Master)]
    public async Task<IActionResult> GetDetail([FromQuery] SubCategoryDetailQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpPut("Update")]
    [MustHavePermission(DefaultActions.Update, DefaultResource.Master)]
    public async Task<IActionResult> Update([FromBody] UpdateSubCategoryCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpDelete("Delete")]
    [MustHavePermission(DefaultActions.Delete, DefaultResource.Master)]
    public async Task<IActionResult> Delete([FromQuery] DeleteSubCategoryCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpPost("GetList")]
    [MustHavePermission(DefaultActions.View, DefaultResource.Master)]
    public async Task<IActionResult> GetList([FromBody] SubCategoryListQuery command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("GetDropdown")]
    public async Task<IActionResult> GetDropdownList([FromQuery] SubCategoryDropdownQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpGet("Dropdown")]
    public async Task<IActionResult> Dropdown([FromQuery] SubCategoryDropdownQuery query)
    {
        return Ok(await Mediator.Send(query));
    }
}