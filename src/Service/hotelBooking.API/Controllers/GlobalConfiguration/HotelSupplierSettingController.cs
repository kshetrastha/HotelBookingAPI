using hotelBooking.Application.Features.HotelSupplierSetting.Command;
using hotelBooking.Application.Features.HotelSupplierSetting.Query;
using hotelBooking.Application.Features.TravelPrologue.Command;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.GlobalConfiguration
{
    [Route("api/[controller]")]
    [ApiController]
    public class HotelSupplierSettingController : BaseController
    {
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await Mediator.Send(new Application.Features.HotelSupplierSetting.Query.GetListQuery()));
        }
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] Application.Features.HotelSupplierSetting.Command.AddUpdateCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(Guid id)
        {
            return Ok(await Mediator.Send(new Application.Features.HotelSupplierSetting.Query.GetByIdQuery { Id = id }));
        }
        [HttpPost("AddInternalHotel")]
        public async Task<IActionResult> AddInternalHotel(AddInternalHotelCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        [HttpGet("GetInternalHotelList")]
        public async Task<IActionResult> GetInternalHotelList(string SupplierId)
        {
            return Ok(await Mediator.Send(new GetInternalHotelCommand { HotelSupplierSettingsId = SupplierId}));
        }
        [HttpPost("ChangeInternalHotelStatus")]
        public async Task<IActionResult> ChangeInternalHotelStatus(ChangeInternalHotelStatusCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
    }
}
    
