using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetPropertyDetail
{
    public class GetPropertyDetailQuery : IRequest<ResponseModel<PropertyDto>>
    {
        public Guid Id { get; set; }

    }
}
