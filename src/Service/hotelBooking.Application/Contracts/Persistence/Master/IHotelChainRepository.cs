using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Master.Command.DeleteHotelChain;
using hotelBooking.Application.Features.Master.Queries.GetHotelChainDetail;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using hotelBooking.Application.Features.Master.Queries.GetHotelChainList;
using hotelBooking.Application.Features.Master.Queries.GetHotelChainList.Dto;

namespace hotelBooking.Application.Contracts.Persistence.Master
{
    public interface IHotelChainRepository : IRepositoryBase<HotelChain>
    {
        Task<int> Delete(DeleteHotelChainCommand model);
        Task<HotelChainDto> GetDetail(GetHotelChainDetailQuery model);
        Task<HotelChainPaginationDto> GetList(GetHotelChainListQuery model);
    }
}
