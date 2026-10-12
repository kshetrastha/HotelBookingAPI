using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.UpdateHotelAddress
{
    public class UpdateHotelAddressCommandHandler : IRequestHandler<UpdateHotelAddressCommand, ResponseModel<string>>
    {
        private const string _message = "Hotel Address updated successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        public UpdateHotelAddressCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(UpdateHotelAddressCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<HotelAddress>(request);
                data.City = data.City.Trim();
                _repository.hotelAddressRepository.Update(data);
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
