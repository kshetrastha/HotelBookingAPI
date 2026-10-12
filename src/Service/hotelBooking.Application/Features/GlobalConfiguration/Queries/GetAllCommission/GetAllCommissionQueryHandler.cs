using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.GlobalSettings.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.GlobalConfiguration.Queries.GetAllCommission
{
    public class GetAllCommissionQueryHandler : IRequestHandler<GetAllCommissionQuery, ResponseModel<List<HotelCommissionDto>>>
    {
        private readonly IRepositoryManager _repository;

        public GetAllCommissionQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<List<HotelCommissionDto>>> Handle(GetAllCommissionQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.hotelCommissionRepository.UpdateNewAndGetAll(request);
            return new ResponseModel<List<HotelCommissionDto>>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
