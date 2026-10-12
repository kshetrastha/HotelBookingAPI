using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.PopularLandmark;

namespace Application.Interface.SuperAdmin.Hotel
{
    public interface IPopularLandmarkService: ITransientService
    {
        Task<ResponseModel<string>> Add(PopularLandmarkDto model);
        Task<ResponseModel<string>> Update(PopularLandmarkDto model);
        Task<List<PopularLandmarkDto>> GetList(Guid HotelId);
    }
}
