using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelTransaction.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelTransaction
{
    public class GetHotelTransactionQueryHandler : IRequestHandler<GetHotelTransactionQuery, ResponseModel<HotelTransactionPaginationModel>>
    {
        private readonly IRepositoryManager _repository;

        public GetHotelTransactionQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<HotelTransactionPaginationModel>> Handle(GetHotelTransactionQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.hotelTranscationRepository.GetAll(request);
            return new ResponseModel<HotelTransactionPaginationModel>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
