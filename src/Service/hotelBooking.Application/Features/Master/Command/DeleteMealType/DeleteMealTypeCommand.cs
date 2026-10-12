using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteMealType
{
    public class DeleteMealTypeCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
    }
}
