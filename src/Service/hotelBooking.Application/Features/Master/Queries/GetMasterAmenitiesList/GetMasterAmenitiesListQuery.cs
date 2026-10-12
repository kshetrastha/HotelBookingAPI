using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Master.Queries.GetMasterAmenitiesList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetMasterAmenitiesList
{
    public class GetMasterAmenitiesListQuery : PaginationModel,IRequest<ResponseModel<AmenitiesPaginationDto>>
    {
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
    }
}
