using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetMasterFacilitiesDetail
{
    public class GetMasterFacilitiesDetailQuery : IRequest<ResponseModel<FacilitiesDto>>
    {
        public Guid Id { get; set; }
    }
}
