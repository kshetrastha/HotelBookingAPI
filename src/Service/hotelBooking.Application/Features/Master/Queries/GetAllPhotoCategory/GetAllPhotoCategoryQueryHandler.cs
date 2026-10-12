using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Master.Queries.GetAllPhotoCategory.Model;
using hotelBooking.Application.Features.Master.Queries.GetPhotoCategoryList.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetAllPhotoCategory
{
    public class GetAllPhotoCategoryQueryHandler : IRequestHandler<GetAllPhotoCategoryQuery, ResponseModel<List<BaiscPhotoCategoryDto>>>
    {
        private readonly IRepositoryManager _repositoryManager;

        public GetAllPhotoCategoryQueryHandler(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }
        public async Task<ResponseModel<List<BaiscPhotoCategoryDto>>> Handle(GetAllPhotoCategoryQuery request, CancellationToken cancellationToken)
        {
            var data = await _repositoryManager.photocategoryRepository.GetAllAsync(request);
            return new ResponseModel<List<BaiscPhotoCategoryDto>>
            {
                Succeeded = true,
                Message = MessageConstants.Fetched,
                Data = data
            };
        }
    }
}
