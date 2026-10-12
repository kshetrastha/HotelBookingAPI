using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Master.Queries.GetClientTypeList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetClientTypeList
{
    public class GetClientTypeListQueryHandler : IRequestHandler<GetClientTypeListQuery, ResponseModel<ClientTypePaginationDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetClientTypeListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<ClientTypePaginationDto>> Handle(GetClientTypeListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.clientTypeRepository.GetListAsync(request);
                return new ResponseModel<ClientTypePaginationDto>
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
