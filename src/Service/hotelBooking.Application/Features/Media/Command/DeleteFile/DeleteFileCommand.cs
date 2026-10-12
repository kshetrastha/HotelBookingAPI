using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Media.Command.DeleteFile
{
    public class DeleteFileCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
    }
}
