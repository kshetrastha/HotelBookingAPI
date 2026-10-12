using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.DynamicPages.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.DynamicPages.Queries.GetAllPage
{
    public class GetAllPageQuery : IRequest<ResponseModel<List<DynamicPageDto>>>
    {
    }
}
