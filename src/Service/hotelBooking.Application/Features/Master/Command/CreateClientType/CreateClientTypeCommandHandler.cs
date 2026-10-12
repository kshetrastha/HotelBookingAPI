using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreateClientType
{
    public class CreateClientTypeCommandHandler : IRequestHandler<CreateClientTypeCommand, ResponseModel<string>>
    {
        private readonly string _message = "Client type created sucessfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        public CreateClientTypeCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(CreateClientTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<ClientType>(request);
                _repository.clientTypeRepository.Create(data);
                await _repository.SaveAsync();
                return new ResponseModel<string>
                {
                    Message = _message,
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
