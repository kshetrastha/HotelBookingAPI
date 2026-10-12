using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Master.Queries.GetPhotoCategoryList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetPhotoCategoryList
{
    public class GetPhotoCategoryListQueryHandler : IRequestHandler<GetPhotoCategoryListQuery, ResponseModel<PhotoCategoryPaginationDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetPhotoCategoryListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<PhotoCategoryPaginationDto>> Handle(GetPhotoCategoryListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.photocategoryRepository.GetListAsync(request);
                return new ResponseModel<PhotoCategoryPaginationDto>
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
            throw new NotImplementedException();
        }
    }
}
