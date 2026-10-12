using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Region.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Region.Queries.GetStateDropdown
{
    public class GetStateDropdownQueryHandler : IRequestHandler<GetStateDropdownQuery, ResponseModel<List<RegionDropdownModel>>>
    {
        private readonly IRepositoryManager _repository;

        public GetStateDropdownQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<List<RegionDropdownModel>>> Handle(GetStateDropdownQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.regionRepository.GetStateDropdown(request);
            return new ResponseModel<List<RegionDropdownModel>>()
            {
                Data = data,
                Succeeded = true,
                Message = "Fetched Successfully."
            };
        }
    }
}
