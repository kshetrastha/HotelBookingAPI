using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.Master.Queries.GetAllCancellationPolicy;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Queries.GetSurChargeTypeDropdown
{
    public class GetSurchargeTypeDropdownQueryHandler : IRequestHandler<GetSurchargeTypeDropdownQuery, ResponseModel<List<ParentDropdownModel>>>
    {
        private readonly IRepositoryManager _repositoryManager;

        public GetSurchargeTypeDropdownQueryHandler(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }
        public async Task<ResponseModel<List<ParentDropdownModel>>> Handle(GetSurchargeTypeDropdownQuery request, CancellationToken cancellationToken)
        {
            var data = await _repositoryManager.surChargeTypeRepository.GetDropdown(request);
            return new ResponseModel<List<ParentDropdownModel>>
            {
                Succeeded = true,
                Message = MessageConstants.Fetched,
                Data = data
            };
        }
    }
}
