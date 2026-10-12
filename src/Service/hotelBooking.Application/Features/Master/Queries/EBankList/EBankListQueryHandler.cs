using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Master.Queries.EBankList.Dto;
using hotelBooking.Application.Features.Master.Queries.GetMasterFacilitiesList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.EBankList
{
    public class EBankListQueryHandler : IRequestHandler<EBankListQuery, ResponseModel<EBankPaginationDto>>
    {
        private readonly IRepositoryManager _repository;

        public EBankListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<EBankPaginationDto>> Handle(EBankListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.eBankRepository.GetListAsync(request);
                return new ResponseModel<EBankPaginationDto>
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
