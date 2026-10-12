using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.UpdateHotelConfiguration
{
    public class UpdateHotelConfigurationCommandHandler : IRequestHandler<UpdateHotelConfigurationCommand, ResponseModel<string>>
    {
        private readonly string _message = "Hotel configuration updated successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public UpdateHotelConfigurationCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(UpdateHotelConfigurationCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<HotelConfiguration>(request);
                var existingData = _repository.hotelConfigurationRepository.FindById(request.Id);
                existingData.TotalStories = data.TotalStories;
                existingData.ChildAge = data.ChildAge;
                existingData.InfantAge = data.InfantAge;
                existingData.GroupNumber = data.GroupNumber;
                existingData.IsActive = data.IsActive;
                existingData.IsAllowOverBooking = data.IsAllowOverBooking;
                existingData.HotelCurrency = data.HotelCurrency;
                existingData.ChildConfig = data.ChildConfig;
                _repository.hotelConfigurationRepository.Update(existingData);
                await _repository.SaveAsync();
                return new ResponseModel<string>
                {
                    Succeeded = true,
                    Message = _message,
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
