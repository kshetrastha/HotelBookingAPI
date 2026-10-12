using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.CreateHotelRestriction
{
    public class CreateHotelRestrictionCommandHandler : IRequestHandler<CreateHotelRestrictionCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public CreateHotelRestrictionCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<string>> Handle(CreateHotelRestrictionCommand request, CancellationToken cancellationToken)
        {
            foreach (var item in request.HotelRoomTypeIds)
            {
                var model = _mapper.Map<HotelRestriction>(request);
                model.HotelRoomTypeId = item;
                _repository.hotelRestrictionRepository.Create(model);
            }
            await _repository.SaveAsync();
            return new ResponseModel<string>() { Succeeded = true, Message = MessageConstants.CreatedSuccess("Restrictions") };
        }
    }
}
