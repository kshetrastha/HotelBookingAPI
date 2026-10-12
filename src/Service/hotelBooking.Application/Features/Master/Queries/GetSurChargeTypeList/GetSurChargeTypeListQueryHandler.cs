using hotelBooking.Application.Common.Model;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using hotelBooking.Application.Features.Master.Queries.GetSurChargeTypeList.Dto;
using hotelBooking.Application.Contracts.Persistence.Base;

namespace hotelBooking.Application.Features.Master.Queries.GetSurChargeTypeList
{
    public class GetSurChargeTypeListQueryHandler : IRequestHandler<GetSurChargeTypeListQuery, ResponseModel<SurChargeTypePaginationDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetSurChargeTypeListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<SurChargeTypePaginationDto>> Handle(GetSurChargeTypeListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.surChargeTypeRepository.GetListAsync(request);
                return new ResponseModel<SurChargeTypePaginationDto>
                {
                    Succeeded = true,
                    Message = "Fetched successfully.",
                    Data = data
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
