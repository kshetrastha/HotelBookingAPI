using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetInventoryDetail
{
    public class GetInventoryDetailQueryHandler : IRequestHandler<GetInventoryDetailQuery, ResponseModel<InventoryWithConfiguration>>
    {
        private readonly IRepositoryManager _repository;

        public GetInventoryDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<InventoryWithConfiguration>> Handle(GetInventoryDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.inventoryRepository.GetDetail(request);
            data.InventoryConfiguration = await _repository.inventoryRepository.GetConfigurations(data.Id);
            data.Inclusions = await _repository.inventoryRepository.GetInclusions(data.Id);
            return new ResponseModel<InventoryWithConfiguration>(true,MessageConstants.Fetched, data);
        }
    }
}
