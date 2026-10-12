using HotelBooking_Client.Models.Common;

namespace HotelBooking_Client.Models.Destination
{
    public class PopularDestinationPaginationModel
    {
        public Guid? Id { get; set; }
        public PaginationModel PaginationSetting { get; set; } = new();
        public List<PopularDestinationListViewModel> DataList { get; set; }
    }
}
