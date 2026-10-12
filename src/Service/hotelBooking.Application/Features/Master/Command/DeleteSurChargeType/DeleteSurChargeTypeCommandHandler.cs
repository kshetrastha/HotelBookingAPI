using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Command.DeleteSurChargeType
{
    public class DeleteSurChargeTypeCommandHandler: IRequestHandler<DeleteSurChargeTypeCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public DeleteSurChargeTypeCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<string>> Handle(DeleteSurChargeTypeCommand request, CancellationToken cancellationToken)
        {
            bool status = false;
            if (await _repository.surChargeTypeRepository.Delete(request) > 0)
                status = true;
            return new ResponseModel<string>()
            {
                Succeeded = status,
                Message = status ? MessageConstants.Deleted : MessageConstants.Error
            };
        }
    }
}
