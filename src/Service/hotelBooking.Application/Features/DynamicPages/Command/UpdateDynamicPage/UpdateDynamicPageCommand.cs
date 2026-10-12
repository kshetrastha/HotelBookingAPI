using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.DynamicPages.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.DynamicPages.Command.UpdateDynamicPage
{
    public class UpdateDynamicPageCommand : DynamicPageDto, IRequest<ResponseModel<string>>
    {

    }
}
