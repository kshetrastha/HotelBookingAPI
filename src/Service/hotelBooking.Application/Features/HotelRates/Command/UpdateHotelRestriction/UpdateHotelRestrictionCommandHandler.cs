using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.UpdateHotelRestriction
{
    public class UpdateHotelRestrictionCommandHandler : IRequestHandler<UpdateHotelRestrictionCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public UpdateHotelRestrictionCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<string>> Handle(UpdateHotelRestrictionCommand request, CancellationToken cancellationToken)
        {
            var model = _mapper.Map<HotelRestriction>(request);
            _repository.hotelRestrictionRepository.Update(model);
            await _repository.SaveAsync();
            return new ResponseModel<string>() { Succeeded = true, Message = MessageConstants.UpdatedSuccess("Restriction") };
        }
    }
}
