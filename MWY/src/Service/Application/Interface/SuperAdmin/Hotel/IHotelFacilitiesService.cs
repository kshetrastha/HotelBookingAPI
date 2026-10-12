using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.HotelFacilities;

namespace Application.Interface.SuperAdmin.Hotel
{
    public interface IHotelFacilitiesService : ITransientService
    {
        Task<List<HotelFacilitiesDetail>> Get(Guid HotelId);
        Task<ResponseModel<string>> AddOrUpdate(HotelFacilitiesCreateListModel model);
    }
}
