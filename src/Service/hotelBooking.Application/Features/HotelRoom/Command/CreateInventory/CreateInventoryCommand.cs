using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Command.CreateInventory
{
    public class CreateInventoryCommand : IRequest<ResponseModel<string>>
    {
        public CreateInventoryCommand(List<InventoryCreateModel> inventoryList) => InventoryList = inventoryList;

        public List<InventoryCreateModel> InventoryList { get; set; }
    }

    public class InventoryCreateModel
    {
        public Guid HotelBeddingTypeId { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public Guid HotelDetailsId { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string BeddingName { get; set; } = default!;
        public string RoomTypeName { get; set; } = default!;
        public bool IsEnabled { get; set; }
        public bool IsExtraBed { get; set; }
        public bool IsShared { get; set; }
        public int MaxAdultOccupancy { get; set; }
        public int MaxChildOccupancy { get; set; }
        public int RoomNumber { get; set; }
        public int AvailableRooms { get; set; }
    }
}
