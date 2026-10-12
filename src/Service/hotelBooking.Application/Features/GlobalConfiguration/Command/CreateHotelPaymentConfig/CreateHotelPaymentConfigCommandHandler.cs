using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.GlobalConfiguration.Command.UpdateHotelPaymentConfig;
using hotelBooking.Domain.Entities.GlobalSettings.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Application.Features.GlobalConfiguration.Command.CreateHotelPaymentConfig
{
    public class CreateHotelPaymentConfigCommandHandler : IRequestHandler<CreateHotelPaymentConfigCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;

        public CreateHotelPaymentConfigCommandHandler(IRepositoryManager repository, IMapper mapper, IMediator mediator)
        {
            _repository = repository;
            _mapper = mapper;
            _mediator = mediator;
        }

        public async Task<ResponseModel<string>> Handle(CreateHotelPaymentConfigCommand request, CancellationToken cancellationToken)
        {
            var data = _mapper.Map<HotelPaymentConfig>(request);
            var existingData = await _repository.hotelPaymentConfigRepository.FindByCondition(x => x.HotelDetailsId == request.HotelDetailsId, true).FirstOrDefaultAsync();
            if (existingData != null)
            {
                var updateRequest = _mapper.Map<UpdateHotelPaymentConfigCommand>(existingData);
                return await _mediator.Send(updateRequest);
            }
            _repository.hotelPaymentConfigRepository.Create(data);
            await _repository.SaveAsync();
            return new ResponseModel<string>()
            {
                Succeeded = true,
                Message = MessageConstants.CreatedSuccess("Details")
            };
        }
    }
}
