using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.UpdateChargeables
{
    public class UpdateChargeablesCommandHandler : IRequestHandler<UpdateChargeablesCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public UpdateChargeablesCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<string>> Handle(UpdateChargeablesCommand request, CancellationToken cancellationToken)
        {
            _repository.chargeablesRepository.UpdateDetail(_mapper.Map<Chargeables>(request));
            await _repository.SaveAsync();
            return new ResponseModel<string>(true, MessageConstants.UpdatedSuccess("Chargeables"), null);
        }
    }
}
