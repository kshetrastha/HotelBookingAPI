using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetPropertyDropdown
{
    public class GetPropertyDropdownQueryHandler : IRequestHandler<GetPropertyDropdownQuery, ResponseModel<List<ParentDropdownModel>>>
    {
        private readonly IRepositoryManager _repository;

        public GetPropertyDropdownQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<List<ParentDropdownModel>>> Handle(GetPropertyDropdownQuery request, CancellationToken cancellationToken)
        {

            var data = await _repository.propertyRepository.GetDropdown(request);
            return new ResponseModel<List<ParentDropdownModel>>()
            {
                Message = "Fetched Successfully!",
                Succeeded = true,
                Data = data
            };
        }
    }
}
