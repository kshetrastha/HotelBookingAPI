using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;
using MediatR.Pipeline;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Queries.GetRestrictionTypeDetail
{
    public class GetRestrictionTypeDetailQueryHandler : IRequestHandler<GetRestrictionTypeDetailQuery, ResponseModel<RestrictionTypeDto>>
    {
        private readonly IRepositoryManager _repository;

        public GetRestrictionTypeDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<RestrictionTypeDto>> Handle(GetRestrictionTypeDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.restrictionTypeRepository.GetDetail(request);
            return new ResponseModel<RestrictionTypeDto>()
            {
                Data = data,
                Succeeded = true,
                Message = "Fetched Successfully."
            };
        }
    }
}
