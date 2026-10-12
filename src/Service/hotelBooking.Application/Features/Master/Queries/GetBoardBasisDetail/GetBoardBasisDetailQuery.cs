using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetBoardBasisDetail
{
    public class GetBoardBasisDetailQuery : IRequest<ResponseModel<BoardBasisDto>>
    {
        public Guid Id { get; set; }
    }
}
