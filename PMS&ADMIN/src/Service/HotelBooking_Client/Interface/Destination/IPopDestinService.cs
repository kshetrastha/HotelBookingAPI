using HotelBooking_Client.Interface.Common;
using HotelBooking_Client.Models.Destination;

namespace HotelBooking_Client.Interface.Destination
{
    public interface IPopDestinService : ITransientService
    {
        Task<PopularDestinationPaginationModel> GetAll(PopularDestinationPaginationModel model);
        Task<PopularDestinationDetailViewModel> GetDetail(Guid Id);
        Task<List<TopDestinationViewModel>> TopDestination();
    }
}
