using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Client.Queries.RoomDetail
{
    public class GetRoomDetailQuery : IRequest<ResponseModel<RoomDetailSearchDto>>
    {
        public Guid BeddingRoomTypeMatrixId { get; set; }
        public string? Origin { get; set; }
    }
}
