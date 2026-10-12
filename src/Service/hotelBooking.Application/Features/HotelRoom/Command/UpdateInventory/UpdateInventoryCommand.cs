using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRoom.Command.CreateInventory;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Command.UpdateInventory
{
    public class UpdateInventoryCommand : IRequest<ResponseModel<string>>
    {
        public UpdateInventoryCommand(List<InventoryBasicUpdateModel> inventoryList) => InventoryList = inventoryList;

        public List<InventoryBasicUpdateModel> InventoryList { get; set; }

    }

    public class InventoryBasicUpdateModel
    {
        public Guid Id { get; set; }
        public Guid HotelBeddingTypeId { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public Guid HotelDetailsId { get; set; }
        public bool IsEnabled { get; set; }
        public bool IsActive { get; set; }
    }
}
