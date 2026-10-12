using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.HotelRates.Command.DeleteSurcharge
{
    public class DeleteSurchargeCommandHandler: IRequestHandler<DeleteSurchargeCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public DeleteSurchargeCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<string>> Handle(DeleteSurchargeCommand request, CancellationToken cancellationToken)
        {
            bool status = false;
            if (await _repository.surChargeRepository.Delete(request) > 0)
                status = true;
            return new ResponseModel<string>()
            {
                Succeeded = status,
                Message = status ? MessageConstants.Deleted : MessageConstants.Error
            };
        }
    }
}
