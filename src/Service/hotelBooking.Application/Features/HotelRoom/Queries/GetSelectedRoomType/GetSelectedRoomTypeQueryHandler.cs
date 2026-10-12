using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomType.Dto;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetSelectedRoomType
{
    public class GetSelectedRoomTypeQueryHandler : IRequestHandler<GetSelectedRoomTypeQuery, ResponseModel<List<ParentDropdownModel>>>
    {
        private readonly IRepositoryManager _repository;
        public GetSelectedRoomTypeQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<List<ParentDropdownModel>>> Handle(GetSelectedRoomTypeQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.hotelRoomTypeRepository.GetSelected(request);
                return new ResponseModel<List<ParentDropdownModel>>
                {
                    Succeeded = true,
                    Message = "Fetched successfully.",
                    Data = data
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
