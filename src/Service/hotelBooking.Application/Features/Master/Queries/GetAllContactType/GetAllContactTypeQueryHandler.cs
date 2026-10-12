using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Master.Queries.GetAllContactType.Model;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Queries.GetAllContactType
{
    public class GetAllContactTypeQueryHandler : IRequestHandler<GetAllContactTypeQuery,ResponseModel<List<BasicContactTypeDto>>>
    {
        private readonly IRepositoryManager _repository;
        public GetAllContactTypeQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<List<BasicContactTypeDto>>> Handle(GetAllContactTypeQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.contactTypeRepository.GetAllAsync(request);
            return new ResponseModel<List<BasicContactTypeDto>>
            {
                Succeeded = true,
                Message = MessageConstants.Fetched,
                Data = data
            };
        }
    }
}
