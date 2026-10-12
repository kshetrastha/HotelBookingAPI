using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelSubChainDropDown
{
    public class GetHotelSubChainDropDownQueryHandler : IRequestHandler<GetHotelSubChainDropDownQuery, ResponseModel<List<ParentDropdownModel>>>
    {
        private readonly IRepositoryManager _repository;

        public GetHotelSubChainDropDownQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<List<ParentDropdownModel>>> Handle(GetHotelSubChainDropDownQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.hotelDetailsRepository.GetDropdown(request);
            return new ResponseModel<List<ParentDropdownModel>>()
            {
                Data = data,
                Succeeded = true,
                Message = "Fetched Successfully."
            };
        }
    }
}
