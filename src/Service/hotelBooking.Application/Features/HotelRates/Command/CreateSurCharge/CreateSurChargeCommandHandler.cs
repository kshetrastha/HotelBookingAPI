using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.HotelRates.Command.CreateSurCharge
{
    public class CreateSurChargeCommandHandler : IRequestHandler<CreateSurChargeCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public CreateSurChargeCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(CreateSurChargeCommand request, CancellationToken cancellationToken)
        {
            foreach (var item in request.HotelRoomTypeIds)
            {
                var model = _mapper.Map<SurCharge>(request);
                model.HotelRoomTypeId = item;
                _repository.surChargeRepository.Create(model);
            }
            await _repository.SaveAsync();
            return new ResponseModel<string>() { Succeeded = true, Message = MessageConstants.CreatedSuccess("SurCharge") };
        }
    }
}
