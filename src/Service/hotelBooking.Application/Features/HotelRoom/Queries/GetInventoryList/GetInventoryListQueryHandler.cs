using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetInventoryList
{
    public class GetInventoryListQueryHandler : IRequestHandler<GetInventoryListQuery, ResponseModel<List<InventoryDto>>>
    {
        private readonly IRepositoryManager _repository;

        public GetInventoryListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<List<InventoryDto>>> Handle(GetInventoryListQuery request, CancellationToken cancellationToken)
        {
            var newData = await _repository.inventoryRepository.GetNewList(request);
            if (newData.Any())
            {
                await _repository.inventoryRepository.AddUpdateBasedOnCondition(newData);
                await _repository.SaveAsync();
            }

            var data = await _repository.inventoryRepository.GetList(request);
            return new ResponseModel<List<InventoryDto>>()
            {
                Data = data,
                Succeeded = true,
                Message = "Fetched Successfully."
            };
        }
    }
}
