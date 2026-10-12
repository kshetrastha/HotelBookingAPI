using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRoom.Queries.GetInventoryListForRate.Dto;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetInventoryListForRate
{
    public class GetInventoryListForRateQueryHandler : IRequestHandler<GetInventoryListForRateQuery, ResponseModel<List<InventoryDtoForRate>>>
    {
        private readonly IRepositoryManager _repository;

        public GetInventoryListForRateQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<List<InventoryDtoForRate>>> Handle(GetInventoryListForRateQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.inventoryRepository.GetListForRate(request);
            return new ResponseModel<List<InventoryDtoForRate>>()
            {
                Data = data,
                Succeeded = true,
                Message = "Fetched Successfully."
            };
        }
    }
}
