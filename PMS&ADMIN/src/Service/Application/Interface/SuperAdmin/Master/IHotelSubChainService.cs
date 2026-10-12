using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.HotelSubChain;

namespace Application.Interface.SuperAdmin.Master
{
    public interface IHotelSubChainService : ITransientService
    {
        Task<HotelSubChainPaginationModel> GetAll(HotelSubChainPaginationModel model);
        Task<ResponseModel<string>> Create(HotelSubChainCreateModel model);
        Task<ResponseModel<string>> Update(HotelSubChainUpdateModel model);
        Task<HotelSubChainDto> GetById(Guid Id);
        Task<ResponseModel<string>> Delete(Guid Id);
    }
}
