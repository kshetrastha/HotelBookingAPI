using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.Master.Queries.GetMealTypeDropdown;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Hotel.Queries.GetChildAgeDropdown
{
    public class GetChildAgeDropdownQueryHandler :IRequestHandler<GetChildAgeDropdownQuery, ResponseModel<List<ParentDropdownModel>>>
    {
        private readonly IRepositoryManager _repository;

        public GetChildAgeDropdownQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<List<ParentDropdownModel>>> Handle(GetChildAgeDropdownQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.hotelConfigurationRepository.GetChildAgeDropdown(request);
            return new ResponseModel<List<ParentDropdownModel>>()
            {
                Message = "Fetched Successfully!",
                Succeeded = true,
                Data = data
            };
        }
    }
}
