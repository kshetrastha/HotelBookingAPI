using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Master.Command.DeleteMealType;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Command.DeleteRestrictionType
{
    public class DeleteRestrictionTypeCommandHandler :IRequestHandler<DeleteRestrictionTypeCommand,ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        public DeleteRestrictionTypeCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(DeleteRestrictionTypeCommand request, CancellationToken cancellationToken)
        {
            bool status = false;
            if (await _repository.restrictionTypeRepository.Delete(request) > 0)
                status = true;
            return new ResponseModel<string>()
            {
                Succeeded = status,
                Message = status ? "Deleted Successfully." : "Internal server error."
            };
        }
    }
}
