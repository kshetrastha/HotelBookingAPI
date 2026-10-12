using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Master.Queries.GetBeddingTypeList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetBeddingTypeList
{
    public class GetBeddingTypeListQueryHandler : IRequestHandler<GetBeddingTypeListQuery, ResponseModel<BeddingTypePaginationDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetBeddingTypeListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<BeddingTypePaginationDto>> Handle(GetBeddingTypeListQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.beddingTypeRepository.GetListAsync(request);
            return new ResponseModel<BeddingTypePaginationDto>
            {
                Data = data,
                Succeeded = true,
                Message = "Fetched successfully."
            };
        }
    }
}
