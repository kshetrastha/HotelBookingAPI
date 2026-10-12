using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetAmenitiesDetail
{
    public class GetAmenitiesDetailQuery : IRequest<ResponseModel<AmenitiesDto>>
    {
        public Guid Id { get; set; }
    }
}
