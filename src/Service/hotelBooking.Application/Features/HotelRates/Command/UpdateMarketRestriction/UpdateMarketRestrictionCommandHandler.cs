using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.UpdateMarketRestriction
{
    public class UpdateMarketRestrictionCommandHandler : IRequestHandler<UpdateMarketRestrictionCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public UpdateMarketRestrictionCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<string>> Handle(UpdateMarketRestrictionCommand request, CancellationToken cancellationToken)
        {
            var data = _mapper.Map<List<MarketRestriction>>(request.DataList);
            await _repository.marketRestrictionRepository.UpdateRangeAsync(data);
            await _repository.SaveAsync();
            return new ResponseModel<string> { Succeeded = true, Message = MessageConstants.UpdatedSuccess("Market Restriction") };
        }
    }
}
