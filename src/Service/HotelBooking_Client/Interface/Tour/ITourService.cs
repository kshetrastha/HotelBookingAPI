using HotelBooking_Client.Interface.Common;
using HotelBooking_Client.Models.Tour;

namespace HotelBooking_Client.Interface.Tour
{
    public interface ITourService : ITransientService
    {
        Task<TourListPaginationModel> GetAll(TourListPaginationModel query);
        Task<TourListModel> GetDetail(Guid Id);
        Task<string> GetContent(Guid Id);
    }
}
