using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreateProperty
{
    public class CreatePropertyCommandHandler : IRequestHandler<CreatePropertyCommand, ResponseModel<string>>
    {
        private readonly string _message = "Property added successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        public CreatePropertyCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(CreatePropertyCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<Property>(request);
                _repository.propertyRepository.Create(data);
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
