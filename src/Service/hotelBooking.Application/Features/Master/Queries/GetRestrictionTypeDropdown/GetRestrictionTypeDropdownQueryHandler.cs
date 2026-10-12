using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Queries.GetRestrictionTypeDropdown
{
    public class GetRestrictionTypeDropdownQueryHandler :IRequestHandler<GetRestrictionTypeDropdownQuery, ResponseModel<List<ParentDropdownModel>>>
    {
        private readonly IRepositoryManager _repository;
        public GetRestrictionTypeDropdownQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;   
        }
       
        public async Task<ResponseModel<List<ParentDropdownModel>>> Handle(GetRestrictionTypeDropdownQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.restrictionTypeRepository.GetDropdown(request);
            return new ResponseModel<List<ParentDropdownModel>>()
            {
                Message = "Fetched Successfully!",
                Succeeded = true,
                Data = data
            };
        }
    }
}
