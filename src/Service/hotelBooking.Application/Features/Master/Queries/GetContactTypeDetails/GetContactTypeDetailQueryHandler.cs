using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Master.Queries.GetContactTypeList.Dto;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Queries.GetContactTypeDetails
{
    public class GetContactTypeDetailQueryHandler : IRequestHandler<GetContactTypeDetailQuery,ResponseModel<ContactTypeDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetContactTypeDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<ContactTypeDto>> Handle(GetContactTypeDetailQuery request,CancellationToken cancellationToken)
        {
            var data = await _repository.contactTypeRepository.GetDetail(request);
            return new ResponseModel<ContactTypeDto>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };

        }
    }
}
