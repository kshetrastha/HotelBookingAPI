using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.HotelRates.Command.UpdateSurchargeList
{
    public class UpdateSurchargeListCommandHandler: IRequestHandler<UpdateSurchargeListCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public UpdateSurchargeListCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(UpdateSurchargeListCommand request, CancellationToken cancellationToken)
        {
            await _repository.surChargeRepository.UpdateList(request);
            return new ResponseModel<string>() { Succeeded = true, Message = MessageConstants.UpdatedSuccess("Surcharge") };
        }
    }
}
