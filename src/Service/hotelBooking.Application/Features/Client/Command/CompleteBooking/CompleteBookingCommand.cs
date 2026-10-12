using hotelBooking.Application.Common.Model;
using hotelBooking.Shared.PaymentModel.SenangPayModels;
using MediatR;

namespace hotelBooking.Application.Features.Client.Command.CompleteBooking
{
    public class CompleteBookingCommand : SenangPayResponseModel, IRequest<ResponseModel<string>>
    {
    }
}
