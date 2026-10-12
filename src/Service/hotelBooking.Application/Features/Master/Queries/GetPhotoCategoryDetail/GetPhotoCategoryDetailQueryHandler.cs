using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetPhotoCategoryDetail
{
    public class GetPhotoCategoryDetailQueryHandler : IRequestHandler<GetPhotoCategoryDetailQuery, ResponseModel<PhotoCategoryDto>>
    {
        private readonly IRepositoryManager _repository;

        public GetPhotoCategoryDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<PhotoCategoryDto>> Handle(GetPhotoCategoryDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.photocategoryRepository.GetDetails(request);
            return new ResponseModel<PhotoCategoryDto>()
            {
                Data = data,
                Succeeded = true,
                Message = "Fetched Successfully."
            };
        }
    }
}
