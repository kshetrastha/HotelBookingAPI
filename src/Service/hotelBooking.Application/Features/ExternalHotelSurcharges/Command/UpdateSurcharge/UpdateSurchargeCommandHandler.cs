using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.ExternalHotelSurcharges.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.ExternalHotelSurcharges.Command.UpdateSurcharge
{
    public class UpdateSurchargeCommandHandler : IRequestHandler<UpdateSurchargeCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        public UpdateSurchargeCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<string>> Handle(UpdateSurchargeCommand request, CancellationToken cancellationToken)
        {
            var model = _mapper.Map<ExternalHotelSurcharge>(request);           
            await _repository.externalHotelSurchaseRepository.UpdateAsync(model);

            await _repository.SaveAsync();
            return new ResponseModel<string>() { Succeeded = true, Message = MessageConstants.UpdatedSuccess("SurCharge") };
        }
    }
}
