using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRates.Command.DeleteChargeables;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.HotelRates.Command.DeleteCancellation
{
    public class DeleteCancellationCommandHandler: IRequestHandler<DeleteCancellationCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public DeleteCancellationCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(DeleteCancellationCommand request, CancellationToken cancellationToken)
        {
            bool status = false;
            if (await _repository.hotelCancellationRepository.Delete(request) > 0)
                status = true;
            return new ResponseModel<string>()
            {
                Succeeded = status,
                Message = status ? MessageConstants.Deleted : MessageConstants.Error
            };
        }
    }
}
