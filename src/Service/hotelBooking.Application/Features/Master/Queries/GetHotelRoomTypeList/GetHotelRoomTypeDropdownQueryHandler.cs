using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.Master.Queries.GetRoomTypeDropdown;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Queries.GetHotelRoomTypeList
{
    public class GetHotelRoomTypeDropdownQueryHandler : IRequestHandler<GetHotelRoomTypeDropdownQuery, ResponseModel<List<ParentDropdownModel>>>
    {
        private readonly IRepositoryManager _repository;

        public GetHotelRoomTypeDropdownQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<List<ParentDropdownModel>>> Handle(GetHotelRoomTypeDropdownQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.hotelRoomTypeRepository.GetDropdown(request);
            return new ResponseModel<List<ParentDropdownModel>>()
            {
                Message = MessageConstants.Fetched,
                Succeeded = true,
                Data = data
            };
        }
    }
}
