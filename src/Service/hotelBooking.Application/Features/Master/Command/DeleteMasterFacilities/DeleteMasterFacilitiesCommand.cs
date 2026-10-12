using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteMasterFacilities
{
    public class DeleteMasterFacilitiesCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
    }
}
