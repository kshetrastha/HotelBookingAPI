using hotelBooking.Application.Features.Package.Command.CreatePackageCancelation;
using hotelBooking.Application.Features.Package.Command.CreateStaticPackage;
using hotelBooking.Application.Features.Package.Command.CreateUpdateDayByDayItinerary;
using hotelBooking.Application.Features.Package.Command.CreateUpdateItinerary;
using hotelBooking.Application.Features.Package.Command.CreateUpdatePackageHotel;
using hotelBooking.Application.Features.Package.Command.CreateUpdateStaticPrice;
using hotelBooking.Application.Features.Package.Command.UpdatePackageCancelation;
using hotelBooking.Application.Features.Package.Command.UpdateStaticPackage;
using hotelBooking.Application.Features.Package.Queries.DayByDayItineraryDetail;
using hotelBooking.Application.Features.Package.Queries.DayByDayItineraryList;
using hotelBooking.Application.Features.Package.Queries.ItineraryDetail;
using hotelBooking.Application.Features.Package.Queries.MasterPriceFieldList;
using hotelBooking.Application.Features.Package.Queries.PackageCancellationDetail;
using hotelBooking.Application.Features.Package.Queries.PackageCancellationList;
using hotelBooking.Application.Features.Package.Queries.PackageHotelList;
using hotelBooking.Application.Features.Package.Queries.StaticPackageDetail;
using hotelBooking.Application.Features.Package.Queries.StaticPackageList;
using hotelBooking.Application.Features.Package.Queries.StaticPriceDetail;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Package;
[Route("api/[controller]")]
[ApiController]
public class StaticPackageController : BaseController
{
    [HttpPost("Create")]
    [MustHavePermission(DefaultActions.Create, DefaultResource.Package)]
    public async Task<IActionResult> Create([FromBody] CreateStaticPackageCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("Detail")]
    [MustHavePermission(DefaultActions.View, DefaultResource.Package)]
    public async Task<IActionResult> GetDetail([FromQuery] StaticPackageDetailQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpPut("Update")]
    [MustHavePermission(DefaultActions.Update, DefaultResource.Package)]
    public async Task<IActionResult> Update([FromBody] UpdateStaticPackageCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpPost("GetList")]
    [MustHavePermission(DefaultActions.View, DefaultResource.Package)]
    public async Task<IActionResult> GetList([FromBody] StaticPackageListQuery command)
    {
        return Ok(await Mediator.Send(command));
    }

    #region Itinerary
    [HttpGet("Itinerary")]
    public async Task<IActionResult> Itinerary([FromQuery] ItineraryDetailQuery query)
    {
        query.Origin = GetOriginFromRequest();
        return Ok(await Mediator.Send(query));
    }

    [HttpPost("CreateItinerary")]
    public async Task<IActionResult> Itinerary([FromBody] CreateUpdateItinerary command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpPost("DayByDayItinerary")]
    public async Task<IActionResult> CreateUpdateDayByDayItinerary([FromBody] CreateUpdateDayByDayItineraryCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("DayByDayItinerary")]
    public async Task<IActionResult> DayByDayItinerary([FromQuery] DayByDayItineraryListQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpGet("DayByDayItineraryDetail")]
    public async Task<IActionResult> DayByDayItineraryDetail([FromQuery] DayByDayItineraryDetailQuery query)
    {
        query.Origin = GetOriginFromRequest() + "/";
        return Ok(await Mediator.Send(query));
    }
    #endregion

    #region Cancellation
    [HttpPost("Cancellation/Create")]
    public async Task<IActionResult> CreateCancellation([FromBody] CreatePackageCancelationCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpPut("Cancellation/Update")]
    public async Task<IActionResult> UpdateCancellation([FromBody] UpdatePackageCancellationCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("Cancellation/List")]
    public async Task<IActionResult> CancellationList([FromQuery] PackageCancellationListQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpGet("Cancellation/Detail")]
    public async Task<IActionResult> CancellationDetail([FromQuery] PackageCancellationDetailQuery query)
    {
        return Ok(await Mediator.Send(query));
    }
    #endregion

    #region Price
    [HttpGet("MasterPriceList")]
    public async Task<IActionResult> MasterPriceList([FromQuery] MasterPriceFieldListQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpGet("Price/Detail")]
    public async Task<IActionResult> PriceDetail([FromQuery] StaticPriceDetailQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpPost("Price/CreateUpdate")]
    public async Task<IActionResult> CreateUpdatePrice([FromBody] CreateUpdateStaticPriceCommand command)
    {
        return Ok(await Mediator.Send(command));
    }
    #endregion

    #region Hotel
    [HttpGet("Hotel")]
    public async Task<IActionResult> Hotel([FromQuery] PackageHotelListQuery query)
    {
        return Ok(await Mediator.Send(query));
    }

    [HttpPost("AddUpdateHotel")]
    public async Task<IActionResult> Hotel([FromBody] CreateUpdatePackageHotelCommand command)
    {
        return Ok(await Mediator.Send(command));
    }
    #endregion

    //[HttpGet("DestinationDropdown")]
    //public async Task<IActionResult> DestinationDropdown([FromQuery] DestinationDropdownQuery query)
    //{
    //    return Ok(await Mediator.Send(query));
    //}
}
