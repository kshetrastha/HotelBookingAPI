using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.EBankDropdown
{
    public class EBankDropdownQueryHandler : IRequestHandler<EBankDropdownQuery, ResponseModel<List<ParentDropdownModel>>>
    {
        private readonly IRepositoryManager _repository;

        public EBankDropdownQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<List<ParentDropdownModel>>> Handle(EBankDropdownQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.eBankRepository.GetDropdown(request);
            return new ResponseModel<List<ParentDropdownModel>>()
            {
                Data = data,
                Succeeded = true,
                Message = "Fetched Successfully."
            };
        }
    }
}
