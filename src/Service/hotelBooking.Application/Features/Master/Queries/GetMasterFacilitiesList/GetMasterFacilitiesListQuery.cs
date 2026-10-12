using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Master.Queries.GetMasterFacilitiesList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetMasterFacilitiesList
{
    public class GetMasterFacilitiesListQuery : PaginationModel,IRequest<ResponseModel<FacilitiesPaginationDto>>
    {
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }

    }
}
