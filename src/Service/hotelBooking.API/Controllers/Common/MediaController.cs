using hotelBooking.Application.Features.Media.Command;
using hotelBooking.Application.Features.Media.Command.DeleteFile;
using hotelBooking.Application.Features.Media.Command.UploadSingleFile;
using hotelBooking.Application.Features.Media.Queries.GetFileList;
using Microsoft.AspNetCore.Mvc;

namespace hotelBooking.API.Controllers.Common
{
    [Route("api/[controller]")]
    [ApiController]
    public class MediaController : BaseController
    {

        [HttpPost("UploadFiles")]
        public async Task<IActionResult> UploadFiles([FromForm] UploadFileCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("UploadSingle")]
        public async Task<IActionResult> UploadSingle([FromForm] UploadSingleFileCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost("DeleteFile")]
        public async Task<IActionResult> DeleteFile([FromBody] Guid id)
        {
            DeleteFileCommand command = new DeleteFileCommand();
            command.Id = id;
            return Ok(await Mediator.Send(command));
        }        
        
        [HttpGet("FileList")]
        public async Task<IActionResult> FileList([FromQuery]GetFileListQuery query)
        {
            query.Origin = GetOriginFromRequest();
            return Ok(await Mediator.Send(query));
        }

        
    }
}
