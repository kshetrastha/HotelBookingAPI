using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Master.Queries.GetPropertiesList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetPropertiesList
{
    public class GetPropertiesListQuery : PaginationModel, IRequest<ResponseModel<PropertyPaginationDto>>
    {
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
    }
}
