using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetAllCancellationPolicy
{
    public class GetAllCancellationPolicyQueryHandler : IRequestHandler<GetAllCancellationPolicyQuery, ResponseModel<List<ParentDropdownModel>>>
    {
        private readonly IRepositoryManager _repositoryManager;

        public GetAllCancellationPolicyQueryHandler(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }
        public async Task<ResponseModel<List<ParentDropdownModel>>> Handle(GetAllCancellationPolicyQuery request, CancellationToken cancellationToken)
        {
            var data = await _repositoryManager.cancellationPolicyRepository.GetAllAsync(request);
            return new ResponseModel<List<ParentDropdownModel>>
            {
                Succeeded = true,
                Message = MessageConstants.Fetched,
                Data = data
            };
        }
    }
}
