using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRates.Command.UpdateHotelCancellation;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.HotelRates.Command.UpdateSurCharge
{
    public class UpdateSurChargeCommandHandler: IRequestHandler<UpdateSurChargeCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public UpdateSurChargeCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(UpdateSurChargeCommand request, CancellationToken cancellationToken)
        {
            var model = _mapper.Map<SurCharge>(request);
            _repository.surChargeRepository.Update(model);
            await _repository.SaveAsync();
            return new ResponseModel<string>() { Succeeded = true, Message = MessageConstants.UpdatedSuccess("SurCharge") };
        }
    }
}
