using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.CreateHotelAmenities
{
    public class CreateHotelAmenitiesCommandHandler : IRequestHandler<CreateHotelAmenitiesCommand, ResponseModel<string>>
    {
        private const string _message = "Hotel amenities added successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        public CreateHotelAmenitiesCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(CreateHotelAmenitiesCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<HotelAmenities>(request);
                _repository.hotelAmenitiesRepository.Create(model);
                await _repository.SaveAsync();
                return new ResponseModel<string> { Succeeded = true, Message = _message };
            }catch (Exception)
            {
                throw;
            }
        }
    }
}
