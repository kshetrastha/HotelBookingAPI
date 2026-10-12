using HotelBooking_Client.Interface.Common;
using HotelBooking_Client.Models.Common;
using HotelBooking_Client.Models.DynamicPage;

namespace HotelBooking_Client.Interface.DynamicPage
{
    public interface IDynamicPageService : ITransientService
    {
        Task<ResponseModel<DynamicPageDto>> Detail(Enum.DynamicPage settingType);
    }
}
