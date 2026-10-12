using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.ExternalHotelSurcharges.DatabaseModel;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.ExternalHotelSurcharges.Command.CreateSurcharge
{
    internal class CreateExtSurchargeCommandHandler : IRequestHandler<CreateExtSurchargeCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        public CreateExtSurchargeCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public  async Task<ResponseModel<string>> Handle(CreateExtSurchargeCommand request, CancellationToken cancellationToken)
        {
            var surchargeId = Guid.NewGuid();
            foreach (var item in request.HotelRoomTypeIds)
            {
                var model = _mapper.Map<ExternalHotelSurcharge>(request);
                model.RoomCategory = item;
                model.Source = Shared.Enumerations.BookingEndPoint.PrologueAPI;
                model.SurchargeId = surchargeId;
                await  _repository.externalHotelSurchaseRepository.AddAsync(model);
            }
            await _repository.SaveAsync();
            return new ResponseModel<string>() { Succeeded = true, Message = MessageConstants.CreatedSuccess("SurCharge") };

        }
    }
}
