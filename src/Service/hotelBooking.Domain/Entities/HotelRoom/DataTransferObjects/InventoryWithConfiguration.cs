namespace hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects
{
    public class InventoryWithConfiguration : InventoryDto
    {
        public List<InventoryConfigurationDto> InventoryConfiguration { get; set; }
        public List<InclusionsDto> Inclusions { get; set; }
    }
}
