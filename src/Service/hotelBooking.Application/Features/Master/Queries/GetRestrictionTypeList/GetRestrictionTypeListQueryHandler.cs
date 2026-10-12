using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Master.Queries.GetMealTypeList.Dto;
using hotelBooking.Application.Features.Master.Queries.GetMealTypeList;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using hotelBooking.Application.Features.Master.Queries.GetRestrictionTypeList.Dto;
using hotelBooking.Application.Contracts.Persistence.Base;

namespace hotelBooking.Application.Features.Master.Queries.GetRestrictionTypeList
{
    public class GetRestrictionTypeListQueryHandler : IRequestHandler<GetRestrictionTypeListQuery, ResponseModel<RestrictionTypePaginationDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetRestrictionTypeListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<RestrictionTypePaginationDto>> Handle(GetRestrictionTypeListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.restrictionTypeRepository.GetListAsync(request);
                return new ResponseModel<RestrictionTypePaginationDto>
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
