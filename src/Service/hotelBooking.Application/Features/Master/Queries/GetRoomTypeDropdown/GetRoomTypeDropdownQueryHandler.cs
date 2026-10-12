using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetRoomTypeDropdown
{
    public class GetRoomTypeDropdownQueryHandler : IRequestHandler<GetRoomTypeDropdownQuery, ResponseModel<List<ParentDropdownModel>>>
    {
        private readonly IRepositoryManager _repository;

        public GetRoomTypeDropdownQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<List<ParentDropdownModel>>> Handle(GetRoomTypeDropdownQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.roomTypeRepository.GetDropdown(request);
            return new ResponseModel<List<ParentDropdownModel>>()
            {
                Message = "Fetched Successfully!",
                Succeeded = true,
                Data = data
            };
        }
    }
}
