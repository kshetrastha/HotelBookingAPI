using hotelBooking.Application.Common.Model;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace hotelBooking.Application.Features.Media.Command
{
    public class UploadFileCommand : IRequest<ResponseModel<List<Guid>>>
    {
        public string FileLocation { get; set; }
        public List<IFormFile> Files { get; set; }
    }
}
