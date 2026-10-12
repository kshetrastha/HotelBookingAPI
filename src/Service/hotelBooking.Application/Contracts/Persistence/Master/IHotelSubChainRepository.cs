using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Master.Command.DeleteHotelSubChain;
using hotelBooking.Application.Features.Master.Queries.GetHotelSubChainDetail;
using hotelBooking.Application.Features.Master.Queries.GetHotelSubChainList;
using hotelBooking.Application.Features.Master.Queries.GetHotelSubChainList.Dto;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.Master
{
    public interface IHotelSubChainRepository : IRepositoryBase<HotelSubChain>
    {
        Task<int> Delete(DeleteHotelSubChainCommand model);
        Task<HotelSubChainDto> GetDetail(GetHotelSubChainDetailQuery model);
        Task<HotelSubChainPaginationDto> GetList(GetHotelSubChainListQuery model);
    }
}
