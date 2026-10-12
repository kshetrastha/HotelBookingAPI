using hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomNumber;
using hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomType;
using hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelBeddingType;
using hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelRoomAmenities;
using hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelRoomFacilities;
using hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelRoomType;
using hotelBooking.Application.Features.HotelRoom.Command.UpdateRoomBedding;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomTypeDetail;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomTypeList;
using hotelBooking.Application.Features.HotelRoom.Queries.GetRoomBeddingList;
using hotelBooking.Application.Features.HotelRoom.Queries.GetSelectedRoomType;
using hotelBooking.Application.Features.Master.Queries.GetHotelRoomTypeList;
using hotelBooking.Application.Features.Transfer.Queries.HotelRoomNumberList;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.HotelRoom
{
    [Route("api/Hotel/[controller]")]
    [Authorize]
    public class HotelRoomTypeController : BaseController
    {
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateHotelRoomTypeCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("Detail")]
        public async Task<IActionResult> Detail([FromQuery] GetHotelRoomTypeDetailQuery command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateHotelRoomTypeCommand command)
        {
            if (command.AmenitiesList is not null)
                await Mediator.Send(new UpdateHotelRoomAmenitiesCommand() { AmenitiesList = command.AmenitiesList});
            if (command.FacilitiesList is not null)
                await Mediator.Send(new UpdateHotelRoomFacilitiesCommand() { FacilitiesList = command.FacilitiesList});
            if (command.BeddingList is not null)
                await Mediator.Send(new UpdateHotelBeddingTypeCommand() { BeddingList = command.BeddingList });
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetList")]
        public async Task<IActionResult> GetList([FromQuery] GetHotelRoomTypeListQuery command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetSelectedRoomType")]
        public async Task<IActionResult> GetSelectedRoomType([FromQuery] GetSelectedRoomTypeQuery command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetRoomBeddingList")]
        public async Task<IActionResult> GetRoomBeddingList([FromQuery] GetRoomBeddingListQuery command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut("UpdateRoomBeddingList")]
        public async Task<IActionResult> UpdateRoomBeddingList([FromBody] UpdateRoomBeddingCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll([FromQuery] GetHotelRoomTypeDropdownQuery command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("RoomNumber")]
        public async Task<IActionResult> RoomNumber([FromQuery] HotelRoomNumberListQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        [HttpPost("UpdateRoomNumber")]
        public async Task<IActionResult> UpdateRoomNumber([FromBody] CreateHotelRoomNumberCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        #region commented methods
        //[HttpPost("UploadRoomFiles")]
        //public async Task<IActionResult> UploadNewFile([FromForm] UploadHotelRoomFileCommand command)
        //{
        //    return Ok(await Mediator.Send(command));
        //}

        //[HttpPost("Create")]
        //public async Task<IActionResult> Create([FromBody] CreateHotelRoomTypeCommand command)
        //{
        //    return Ok(await Mediator.Send(command));
        //}
        //[HttpPost("GetList")]
        //public async Task<IActionResult> GetList([FromBody] GetHotelRoomTypeQuery command)
        //{
        //    return Ok(await Mediator.Send(command));
        //}

        //[HttpGet("GetDetail")]
        //public async Task<IActionResult> GetDetail([FromQuery] GetHotelRoomTypeDetailQuery query)
        //{
        //    return Ok(await Mediator.Send(query));
        //}
        #endregion 
    }
}
