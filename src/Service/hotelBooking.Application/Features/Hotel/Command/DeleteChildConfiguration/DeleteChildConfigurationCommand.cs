using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.DeleteChildConfiguration
{
    public class DeleteChildConfigurationCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
    }
}
