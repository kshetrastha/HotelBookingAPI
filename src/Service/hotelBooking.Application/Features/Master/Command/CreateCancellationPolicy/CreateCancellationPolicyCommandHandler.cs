using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreateCancellationPolicy
{
    public class CreateCancellationPolicyCommandHandler : IRequestHandler<CreateCancellationPolicyCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public CreateCancellationPolicyCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<string>> Handle(CreateCancellationPolicyCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<CancellationPolicy>(request);
                _repository.cancellationPolicyRepository.Create(data);
                await _repository.SaveAsync();
                return new ResponseModel<string>()
                {
                    Message = MessageConstants.CreatedSuccess("Cancellation Policy"),
                    Succeeded = true
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
