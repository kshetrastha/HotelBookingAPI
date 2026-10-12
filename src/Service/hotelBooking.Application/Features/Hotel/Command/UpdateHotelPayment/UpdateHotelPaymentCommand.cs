using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.UpdateHotelPayment;

public class UpdateHotelPaymentCommand : HotelPaymentConfigDto, IRequest<ResponseModel<string>>
{
}

