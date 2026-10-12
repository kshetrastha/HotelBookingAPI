using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.UpdateHotelContactPerson
{
    public class UpdateHotelContactPersonCommandHandler : IRequestHandler<UpdateHotelContactPersonCommand, ResponseModel<string>>
    {
        private const string _message = "Hotel contact person updated successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        public UpdateHotelContactPersonCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _mapper = mapper;
            _repository = repository;
        }
        async Task<ResponseModel<string>> IRequestHandler<UpdateHotelContactPersonCommand, ResponseModel<string>>.Handle(UpdateHotelContactPersonCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<HotelContactPerson>(request);
                _repository.hotelContactPersonRepository.Update(model);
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
