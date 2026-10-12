using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Client.Queries.LoyaltyTransaction.Models;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Client.Queries.LoyaltyTransaction
{
    public class LoyaltyTransactionQueryHandler : IRequestHandler<LoyaltyTransactionQuery, ResponseModel<LoyaltyTransactionPaginationDto>>
    {
        private readonly IRepositoryManager _repository;

        public LoyaltyTransactionQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<LoyaltyTransactionPaginationDto>> Handle(LoyaltyTransactionQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.bookingDetailRepository.GetList(request);
            return new ResponseModel<LoyaltyTransactionPaginationDto>
            {
                Succeeded = true,
                Message = MessageConstants.Fetched,
                Data = data
            };
        }
    }
}
