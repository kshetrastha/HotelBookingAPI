using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.CreateHotelContactPerson
{
    public class CreateHotelContactPersonCommandHandler : IRequestHandler<CreateHotelContactPersonCommand, ResponseModel<string>>
    {
        private const string _message = "Hotel contact person added successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        public CreateHotelContactPersonCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(CreateHotelContactPersonCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<HotelContactPerson>(request);
                _repository.hotelContactPersonRepository.Create(model);
                await _repository.SaveAsync();
                return new ResponseModel<string> { Succeeded = true, Message = _message };
            }
            catch (Exception)
            {
                throw;
            }

        }
    }
}
