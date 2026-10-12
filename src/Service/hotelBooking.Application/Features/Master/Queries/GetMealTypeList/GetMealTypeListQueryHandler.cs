using hotelBooking.Application.Common.Model;
using MediatR;
using hotelBooking.Application.Features.Master.Queries.GetMealTypeList.Dto;
using hotelBooking.Application.Contracts.Persistence.Base;

namespace hotelBooking.Application.Features.Master.Queries.GetMealTypeList
{
    public class GetMealTypeListQueryHandler : IRequestHandler<GetMealTypeListQuery, ResponseModel<MealTypePaginationDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetMealTypeListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<MealTypePaginationDto>> Handle(GetMealTypeListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.mealTypeRepository.GetListAsync(request);
                return new ResponseModel<MealTypePaginationDto>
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
