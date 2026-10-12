using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.HotelAmenities;

namespace Application.Interface.SuperAdmin.Hotel
{
    public interface IHotelAmenitiesService : ITransientService
    {
        Task<List<HotelAmenitiesDetail>> Get(Guid HotelId);
        Task<ResponseModel<string>> AddOrUpdate(HotelAmenitiesCreateListModel model);
    }
}
