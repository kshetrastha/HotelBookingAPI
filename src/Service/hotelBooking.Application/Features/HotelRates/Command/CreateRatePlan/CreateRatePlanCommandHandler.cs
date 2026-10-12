using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.CreateRatePlan
{
    public class CreateRatePlanCommandHandler : IRequestHandler<CreateRatePlanCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public CreateRatePlanCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(CreateRatePlanCommand request, CancellationToken cancellationToken)
        {
            var data = _mapper.Map<RatePlan>(request);
            _repository.ratePlanRepository.Create(data);
            await _repository.SaveAsync();
            return new ResponseModel<string>() {
                Succeeded = true,
                Message = MessageConstants.CreatedSuccess("Rate plan")
            };
        }
    }
}
