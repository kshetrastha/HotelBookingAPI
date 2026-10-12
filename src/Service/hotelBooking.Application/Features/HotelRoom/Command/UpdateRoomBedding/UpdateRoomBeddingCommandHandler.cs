using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRoom.Queries.GetRoomBeddingList.Dto;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace hotelBooking.Application.Features.HotelRoom.Command.UpdateRoomBedding
{
    public class UpdateRoomBeddingCommandHandler : IRequestHandler<UpdateRoomBeddingCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public UpdateRoomBeddingCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(UpdateRoomBeddingCommand request, CancellationToken cancellationToken)
        {
            try
            {
                HotelConfiguration? hotelConfiguration = _repository.hotelConfigurationRepository.FindByCondition(x => x.HotelDetailsId == request.HotelDetailsId, true)?.FirstOrDefault();
                if (hotelConfiguration is null)
                {
                    hotelConfiguration = new HotelConfiguration();
                    hotelConfiguration.HotelDetailsId = request.HotelDetailsId;
                    hotelConfiguration.HotelCurrency = "MYR";
                }
                hotelConfiguration.TotalExtraBed = request.TotalExtraBed;
                _repository.hotelConfigurationRepository.Update(hotelConfiguration);

                if (request.BeddingTypeList.Any())
                    await _repository.hotelBeddingRepository.UpdateProvided(request.BeddingTypeList);
                if (request.RoomTypeList.Any())
                    await _repository.hotelRoomTypeRepository.UpdateProvided(request.RoomTypeList);

                await _repository.SaveAsync();
                return new ResponseModel<string>
                {
                    Succeeded = true,
                    Message = MessageConstants.UpdatedSuccess("Configuration"),
                };
            }
            catch (Exception)
            {
                throw;
            }

        }
    }
}
