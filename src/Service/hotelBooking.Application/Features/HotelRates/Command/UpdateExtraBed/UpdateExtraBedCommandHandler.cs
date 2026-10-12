using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.UpdateExtraBed
{
    public class UpdateExtraBedCommandHandler : IRequestHandler<UpdateExtraBedCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public UpdateExtraBedCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<string>> Handle(UpdateExtraBedCommand request, CancellationToken cancellationToken)
        {
            await _repository.ratePlanRepository.UpdateExtraBedConfig(request);
            return new ResponseModel<string>()
            {
                Succeeded = true,
                Message = MessageConstants.UpdatedSuccess("Extra Bed Configuration")
            };
        }
    }
}
