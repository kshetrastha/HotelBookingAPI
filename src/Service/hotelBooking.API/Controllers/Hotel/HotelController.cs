using hotelBooking.Application.Features.Client.Command.HotelPayment;
using hotelBooking.Application.Features.Hotel.Command.CreateDocumentList;
using hotelBooking.Application.Features.Hotel.Command.CreateHotelConfiguration;
using hotelBooking.Application.Features.Hotel.Command.CreateHotelDetail;
using hotelBooking.Application.Features.Hotel.Command.CreateSelfBooking;
using hotelBooking.Application.Features.Hotel.Command.DeleteChildConfiguration;
using hotelBooking.Application.Features.Hotel.Command.DeleteHotelDetail;
using hotelBooking.Application.Features.Hotel.Command.DeleteHotelFile;
using hotelBooking.Application.Features.Hotel.Command.UpdateHotelConfiguration;
using hotelBooking.Application.Features.Hotel.Command.UpdateHotelDetail;
using hotelBooking.Application.Features.Hotel.Command.UpdateHotelPayment;
using hotelBooking.Application.Features.Hotel.Command.UpdateHotelStatus;
using hotelBooking.Application.Features.Hotel.Command.UpdateHotelTransaction;
using hotelBooking.Application.Features.Hotel.Command.UploadHotelFile;
using hotelBooking.Application.Features.Hotel.Queries.GetChildAgeDropdown;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelConfiguration;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelDetail;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelDropdown;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelFileList;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelList;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelName;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelPaymentConfig;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelSubChainDropDown;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown;
using hotelBooking.Infrastructure.Auth.Permission;
using hotelBooking.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Hotel
{
    [Authorize]
    public class HotelController : BaseController
    {
        #region Hotel Details

        [HttpPost("Create")]
        [MustHavePermission(DefaultActions.Create, DefaultResource.Hotel)]
        public async Task<IActionResult> Create([FromBody] CreateHotelDetailCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut("Update")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.Hotel)]
        public async Task<IActionResult> Update([FromBody] UpdateHotelDetailCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("GetAll")]
        [MustHavePermission(DefaultActions.View, DefaultResource.Hotel)]
        public async Task<IActionResult> GetAll([FromBody] GetHotelListQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("GetHotelName")]
        //[MustHavePermission(DefaultActions.View, DefaultResource.Hotel)]
        public async Task<IActionResult> GetHotelName([FromQuery] GetHotelNameQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("GetDetails")]
        [MustHavePermission(DefaultActions.View, DefaultResource.Hotel)]

        public async Task<IActionResult> GetDetails([FromQuery] GetDetailQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPut("UpdateStatus")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.Hotel)]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateHotelStatusCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("Delete")]
        [MustHavePermission(DefaultActions.Delete, DefaultResource.Hotel)]
        public async Task<IActionResult> Delete([FromQuery] DeleteHotelDetailCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        #endregion

        #region Hotel Configuration
        [HttpPost("CreateHotelConfiguration")]
        [MustHavePermission(DefaultActions.Create, DefaultResource.Hotel)]

        public async Task<IActionResult> CreateHotelConfiguration([FromBody] CreateHotelConfigurationCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut("UpdateHotelConfiguration")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.Hotel)]

        public async Task<IActionResult> UpdateHotelConfiguration([FromBody] UpdateHotelConfigurationCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetHotelConfiguration")]
        [MustHavePermission(DefaultActions.View, DefaultResource.Hotel)]

        public async Task<IActionResult> GetHotelConfiguration([FromQuery] GetHotelConfigurationQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpDelete("DeleteChildConfiguration")]
        [MustHavePermission(DefaultActions.Delete, DefaultResource.Hotel)]

        public async Task<IActionResult> DeleteChildConfiguration([FromQuery] DeleteChildConfigurationCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        #endregion

        #region Hotel File
        [HttpPost("GetFileList")]
        [MustHavePermission(DefaultActions.View, DefaultResource.HotelPhotos)]
        public async Task<IActionResult> GetFileList([FromBody] GetHotelFileListQuery query)
        {
            query.Origin = GetOriginFromRequest() + "/";
            return Ok(await Mediator.Send(query));
        }

        [HttpPost("SaveFiles")]
        [MustHavePermission(DefaultActions.Update, DefaultResource.HotelPhotos)]

        public async Task<IActionResult> SaveFiles([FromBody] UploadHotelFileCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("DeleteFile")]
        [MustHavePermission(DefaultActions.Delete, DefaultResource.HotelPhotos)]
        public async Task<IActionResult> DeleteFile([FromQuery] DeleteHotelFileCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        #endregion

        #region Hotel Utilities
        [HttpGet("GetHotelChainDropdown")]
        [MustHavePermission(DefaultActions.View, DefaultResource.Hotel)]

        public async Task<IActionResult> GetHotelChainDropdown([FromQuery] GetParentHotelDropDownQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("GetHotelDropdown")]
        [MustHavePermission(DefaultActions.View, DefaultResource.Hotel)]

        public async Task<IActionResult> GetHotelDropdown([FromQuery] GetHotelDropdownQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("GetHotelSubChainDropdown")]
        [MustHavePermission(DefaultActions.View, DefaultResource.Hotel)]

        public async Task<IActionResult> GetHotelSubChainDropdown([FromQuery] GetHotelSubChainDropDownQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpGet("GetChildAgeDropdown")]
        public async Task<IActionResult> GetChildAgeDropdown([FromQuery] GetChildAgeDropdownQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
        #endregion

        #region Payment Configuration

        [HttpGet("HotelPaymentDetail")]
        public async Task<IActionResult> HotelPaymentDetail([FromQuery] GetHotelPaymentConfigQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPut("UpdatePaymentDetail")]
        public async Task<IActionResult> UpdatePaymentDetail([FromBody] UpdateHotelPaymentCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        #endregion

        [HttpPost("UpdatePaymentStatus")]
        public async Task<IActionResult> UpdatePaymentStatus(UpdateHotelTransactionCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("SelfBooking")]
        public async Task<IActionResult> SelfBooking(CreateSelfBookingCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        
        [HttpPost("AddDocuments")]
        public async Task<IActionResult> AddDocuments(CreateDocumentListCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("PayoutTrigger")]
        public async Task<IActionResult> PayoutTrigger(HotelPaymentCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
    }
}
