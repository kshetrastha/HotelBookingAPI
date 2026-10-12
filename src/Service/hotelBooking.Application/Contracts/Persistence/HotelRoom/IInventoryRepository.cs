using hotelBooking.Application.Features.HotelRoom.Command.DeleteInventory;
using hotelBooking.Application.Features.HotelRoom.Command.DeleteInventoryConfiguration;
using hotelBooking.Application.Features.HotelRoom.Command.DeleteInventoryInclusion;
using hotelBooking.Application.Features.HotelRoom.Queries.GetInventoryDetail;
using hotelBooking.Application.Features.HotelRoom.Queries.GetInventoryList;
using hotelBooking.Application.Features.HotelRoom.Queries.GetInventoryListForRate;
using hotelBooking.Application.Features.HotelRoom.Queries.GetInventoryListForRate.Dto;
using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.HotelRoom
{
    public interface IInventoryRepository
    {
        void Create(BeddingRoomTypeMatrix model);
        void Update(BeddingRoomTypeMatrix model);
        Task UpdateStatus(IEnumerable<BeddingRoomTypeMatrix> model);
        Task AddUpdateBasedOnCondition(IEnumerable<BeddingRoomTypeMatrix> model);
        Task<List<BeddingRoomTypeMatrix>> GetNewList(GetInventoryListQuery query);
        Task<List<InventoryDto>> GetList(GetInventoryListQuery query);
        Task<InventoryWithConfiguration> GetDetail(GetInventoryDetailQuery query);
        Task<List<InventoryConfigurationDto>> GetConfigurations(Guid InventoryId);
        Task<List<InclusionsDto>> GetInclusions(Guid InventoryId);
        Task<int> Delete(DeleteInventoryCommand model);
        Task<int> Delete(DeleteInventoryInclusionCommand model);
        Task<int> Delete(DeleteInventoryConfigurationCommand model);
        Task<List<InventoryDtoForRate>> GetListForRate(GetInventoryListForRateQuery query);

    }
}
