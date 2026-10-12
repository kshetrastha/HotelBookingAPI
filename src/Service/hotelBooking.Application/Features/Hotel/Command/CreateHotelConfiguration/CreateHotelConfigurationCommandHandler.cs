using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.CreateHotelConfiguration
{
    public class CreateHotelConfigurationCommandHandler : IRequestHandler<CreateHotelConfigurationCommand, ResponseModel<string>>
    {
        private readonly string _message ="Hotel configuration created successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        public CreateHotelConfigurationCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(CreateHotelConfigurationCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<HotelConfiguration>(request);
                _repository.hotelConfigurationRepository.Create(data);
                await _repository.SaveAsync();
                return new ResponseModel<string>()
                {
                    Succeeded = true,
                    Message = _message
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
