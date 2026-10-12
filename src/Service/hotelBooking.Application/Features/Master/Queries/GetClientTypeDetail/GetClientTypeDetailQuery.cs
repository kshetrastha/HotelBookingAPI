using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetClientTypeDetail
{
    public class GetClientTypeDetailQuery : IRequest<ResponseModel<ClientTypeDto>>
    {
        public Guid Id { get; set; }
    }
}
