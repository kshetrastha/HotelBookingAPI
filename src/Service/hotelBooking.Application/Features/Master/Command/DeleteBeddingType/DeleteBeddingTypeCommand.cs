using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteBeddingType
{
    public class DeleteBeddingTypeCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
    }
}
