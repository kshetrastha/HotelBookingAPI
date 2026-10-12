using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteMasterAmenities
{
    public class DeleteMasterAmenitiesCommand : IRequest<ResponseModel<string>>
    {
        public required Guid Id { get; set; }
    }
}
