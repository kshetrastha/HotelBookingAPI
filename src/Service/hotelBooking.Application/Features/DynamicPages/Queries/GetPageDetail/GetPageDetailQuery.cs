using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.DynamicPages.DataTransferObjects;
using hotelBooking.Shared.Enumerations.DynamicPages;
using MediatR;

namespace hotelBooking.Application.Features.DynamicPages.Queries.GetPageDetail
{
    public class GetPageDetailQuery : IRequest<ResponseModel<DynamicPageDto>>
    {
        public DynamicPage SettingType { get; set; }
    }
}
