using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetInventoryDetail
{
    public class GetInventoryDetailQuery : IRequest<ResponseModel<InventoryWithConfiguration>>
    {
        public Guid Id { get; set; }
    }
}
