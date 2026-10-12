using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Queries.GetSurChargeTypeDetail
{
    public class GetSurChargeTypeDetailQueryHandler : IRequestHandler<GetSurChargeTypeDetailQuery, ResponseModel<SurChargeTypeDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetSurChargeTypeDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<SurChargeTypeDto>> Handle(GetSurChargeTypeDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.surChargeTypeRepository.GetDetail(request);
            return new ResponseModel<SurChargeTypeDto>()
            {
                Data = data,
                Succeeded = true,
                Message = "Fetched Successfully."
            };
        }

    }
}
