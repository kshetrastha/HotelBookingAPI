using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreateSurchargeType
{
    public class CreateSurChargeTypeCommandHandler : IRequestHandler<CreateSurChargeTypeCommand , ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        public CreateSurChargeTypeCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(CreateSurChargeTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<SurChargeType>(request);
                _repository.surChargeTypeRepository.Create(data);
                await _repository.SaveAsync();
                return new ResponseModel<string>
                {
                    Message = MessageConstants.CreatedSuccess("SurCharge Type"),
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
