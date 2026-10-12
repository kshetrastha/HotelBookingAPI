using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.CreateHotelDetail
{
    public class CreateHotelDetailCommandHandler : IRequestHandler<CreateHotelDetailCommand, ResponseModel<string>>
    {
        private const string _message = "Hotel detail added successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public CreateHotelDetailCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(CreateHotelDetailCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var hotelDetailEntity = _mapper.Map<HotelDetails>(request);
                hotelDetailEntity.HotelChainId = hotelDetailEntity.HotelChainId == new Guid() ? null : hotelDetailEntity.HotelChainId;
                hotelDetailEntity.PropertyId = hotelDetailEntity.PropertyId == new Guid() ? null : hotelDetailEntity.PropertyId;
                hotelDetailEntity.HotelSubChainId = hotelDetailEntity.HotelSubChainId == new Guid() ? null : hotelDetailEntity.HotelSubChainId;
                _repository.hotelDetailsRepository.Create(hotelDetailEntity);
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
