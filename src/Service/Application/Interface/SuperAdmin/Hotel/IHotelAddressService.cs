using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.HotelAddress;

namespace Application.Interface.SuperAdmin.Hotel
{
    public interface IHotelAddressService : ITransientService
    {
        Task<HotelAddressDetailModel> Get(Guid HotelId);
        Task<ResponseModel<string>> Create(HotelAddressAPICreateModel model);
        Task<ResponseModel<string>> Update(HotelAddressAPIUpdateModel model);
    }
}
