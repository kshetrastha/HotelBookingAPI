using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.UpdatePopularLandmark
{
    public class UpdatePopularLandmarkCommand : PopularLandmarkDto, IRequest<ResponseModel<string>>
    {
    }
}
