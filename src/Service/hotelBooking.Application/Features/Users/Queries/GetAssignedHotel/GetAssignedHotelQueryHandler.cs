using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.UserDetails;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Users.Queries.GetAssignedHotel
{
    public class GetAssignedHotelQueryHandler : IRequestHandler<GetAssignedHotelQuery, ResponseModel<List<ParentDropdownModel>>>
    {
        private readonly IUserService _userService;

        public GetAssignedHotelQueryHandler(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<ResponseModel<List<ParentDropdownModel>>> Handle(GetAssignedHotelQuery request, CancellationToken cancellationToken)
        {
            var data = await _userService.GetHotelAsync(request);
            return new ResponseModel<List<ParentDropdownModel>>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
