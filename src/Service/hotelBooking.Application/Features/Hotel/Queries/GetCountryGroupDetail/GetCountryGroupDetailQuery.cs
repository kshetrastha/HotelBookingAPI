using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetCountryGroupDetail
{
    public class GetCountryGroupDetailQuery : IRequest<ResponseModel<UpdateCountryGroupDto>>
    {
        public required Guid GroupNameId { get; set; }
    }
}
