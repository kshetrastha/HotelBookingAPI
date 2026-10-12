using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Master.Queries.GetAllPhotoCategory.Model;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetAllPhotoCategory
{
    public class GetAllPhotoCategoryQuery : IRequest<ResponseModel<List<BaiscPhotoCategoryDto>>>
    {
    }
}
