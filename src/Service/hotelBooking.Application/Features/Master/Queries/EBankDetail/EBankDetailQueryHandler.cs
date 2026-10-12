using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.EBankDetail
{
    public class EBankDetailQueryHandler : IRequestHandler<EBankDetailQuery, ResponseModel<EBankCodeDto>>
    {
        private readonly IRepositoryManager _repository;

        public EBankDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<EBankCodeDto>> Handle(EBankDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.eBankRepository.GetDetails(request);
            return new ResponseModel<EBankCodeDto>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
