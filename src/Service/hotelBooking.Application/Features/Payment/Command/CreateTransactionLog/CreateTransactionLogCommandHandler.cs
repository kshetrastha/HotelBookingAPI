using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Payment.DatabaseModel;
using hotelBooking.Shared.Enumerations.Extension;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Payment.Command.CreateTransactionLog
{
    public class CreateTransactionLogCommandHandler : IRequestHandler<CreateTransactionLogCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public CreateTransactionLogCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<string>> Handle(CreateTransactionLogCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<TransactionLog>(request);
                data.TransTypeDesc = data.TransactionType.GetDescription();
                data.TransactionFor = data.TransactionForType.GetDescription();
                _repository.transactionLogRepository.Create(data);
                await _repository.SaveAsync();
                return new ResponseModel<string>() { Succeeded = true, Message = MessageConstants.CreatedSuccess("Transaction") };
            }
            catch (Exception ex)
            {
                throw;
            }

        }
    }
}
