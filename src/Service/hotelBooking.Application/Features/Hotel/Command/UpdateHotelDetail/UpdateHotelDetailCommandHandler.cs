using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.UpdateHotelDetail
{
    public class UpdateHotelDetailCommandHandler : IRequestHandler<UpdateHotelDetailCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        public UpdateHotelDetailCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(UpdateHotelDetailCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var hotelDetailEntity = _mapper.Map<HotelDetails>(request);
                hotelDetailEntity.HotelChainId = hotelDetailEntity.HotelChainId == new Guid() ? null : hotelDetailEntity.HotelChainId;
                hotelDetailEntity.PropertyId = hotelDetailEntity.PropertyId == new Guid() ? null : hotelDetailEntity.PropertyId;
                hotelDetailEntity.HotelSubChainId = hotelDetailEntity.HotelSubChainId == new Guid() ? null : hotelDetailEntity.HotelSubChainId;
                _repository.hotelDetailsRepository.Update(hotelDetailEntity);
                await _repository.SaveAsync();
                return new ResponseModel<string> { Succeeded = true, Message = "Hotel detail updated successfully." };
            }
            catch (Exception)
            {
                throw;
            }

        }
    }
}
