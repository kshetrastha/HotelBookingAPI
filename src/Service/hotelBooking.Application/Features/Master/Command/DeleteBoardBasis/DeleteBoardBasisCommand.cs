using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteBoardBasis
{
    public class DeleteBoardBasisCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
    }
}
