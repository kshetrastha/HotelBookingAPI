using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Master.Queries.GetContactTypeList.Dto;
using hotelBooking.Application.Features.Master.Queries.GetRoomPhotoList.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Queries.GetContactTypeList
{
    public class GetContactTypeListQueryHandler : IRequestHandler<GetContactTypeListQuery,ResponseModel<ContactTypePaginationDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetContactTypeListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<ContactTypePaginationDto>> Handle(GetContactTypeListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.contactTypeRepository.GetListAsync(request);
                return new ResponseModel<ContactTypePaginationDto>
                {
                    Succeeded = true,
                    Message = MessageConstants.Fetched,
                    Data = data
                };
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
