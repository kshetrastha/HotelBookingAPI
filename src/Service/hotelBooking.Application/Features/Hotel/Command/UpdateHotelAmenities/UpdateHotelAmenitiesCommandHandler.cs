using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.UpdateHotelAmenities
{
    public class UpdateHotelAmenitiesCommandHandler : IRequestHandler<UpdateHotelAmenitiesCommand, ResponseModel<string>>
    {
        private const string _message = "Hotel amenities updated successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        public UpdateHotelAmenitiesCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _mapper = mapper;
            _repository = repository;
        }
        public async Task<ResponseModel<string>> Handle(UpdateHotelAmenitiesCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<IEnumerable<HotelAmenities>>(request.AmenitiesList);
                await _repository.hotelAmenitiesRepository.AddUpdateBasedOnCondition(data);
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
