using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.HotelChain;

namespace Application.Interface.SuperAdmin.Master
{
    public interface IHotelChainService : ITransientService
    {
        Task<HotelChainPaginationModel> GetAll(HotelChainPaginationModel model);
        Task<ResponseModel<string>> Create(HotelChainCreateModel model);
        Task<ResponseModel<string>> Update(HotelChainUpdateModel model);
        Task<HotelChainDto> GetById(Guid Id);
        Task<ResponseModel<string>> Delete(Guid Id);
    }
}
