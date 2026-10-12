using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown
{
    public class GetParentHotelDropDownQueryHandler : IRequestHandler<GetParentHotelDropDownQuery, ResponseModel<List<ParentDropdownModelWithSelection>>>
    {
        private readonly IRepositoryManager _repository;

        public GetParentHotelDropDownQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<List<ParentDropdownModelWithSelection>>> Handle(GetParentHotelDropDownQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.hotelDetailsRepository.GetDropdown(request);
            return new ResponseModel<List<ParentDropdownModelWithSelection>>() {
                Data = data,
                Succeeded = true,
                Message = "Fetched Successfully."
            };
        }
    }
}
