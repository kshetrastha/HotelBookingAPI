using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.GlobalSettings.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.GlobalConfiguration.Command.UpdateHotelPaymentConfig
{
    public class UpdateHotelPaymentConfigCommandHandler : IRequestHandler<UpdateHotelPaymentConfigCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public UpdateHotelPaymentConfigCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<string>> Handle(UpdateHotelPaymentConfigCommand request, CancellationToken cancellationToken)
        {
            var data = _mapper.Map<HotelPaymentConfig>(request);
            _repository.hotelPaymentConfigRepository.Update(data);
            await _repository.SaveAsync();
            return new ResponseModel<string>()
            {
                Succeeded = true,
                Message = MessageConstants.UpdatedSuccess("Details")
            };
        }
    }
}
