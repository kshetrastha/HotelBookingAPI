using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdateProperty
{
    public class UpdatePropertyCommandHandler : IRequestHandler<UpdatePropertyCommand, ResponseModel<string>>
    {
        private readonly string _message = "Property updated successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        public UpdatePropertyCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<string>> Handle(UpdatePropertyCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<Property>(request);
                _repository.propertyRepository.Update(data);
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
