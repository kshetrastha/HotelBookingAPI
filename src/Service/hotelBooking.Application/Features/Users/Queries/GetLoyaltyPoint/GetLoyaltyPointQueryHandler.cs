using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Users.Queries.GetLoyaltyPoint
{
    public class GetLoyaltyPointQueryHandler : IRequestHandler<GetLoyaltyPointQuery, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        public GetLoyaltyPointQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<string>> Handle(GetLoyaltyPointQuery request, CancellationToken cancellationToken)
        {
            var userDetail = await _repository.userDetailsRepository.GetUserDetailByIdAsync(request.UserId);
            return new ResponseModel<string>()
            {
                Succeeded = true,
                Message = MessageConstants.Fetched,
                Data= userDetail.LoyaltyPoint.ToString()
            };
        }
    }
}
