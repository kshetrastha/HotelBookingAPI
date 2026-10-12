using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.DynamicPages.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Application.Features.DynamicPages.Queries.GetPageDetail
{
    public class GetPageDetailQueryHandler : IRequestHandler<GetPageDetailQuery, ResponseModel<DynamicPageDto>>
    {
        private readonly IRepositoryManager _repository;

        public GetPageDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<DynamicPageDto>> Handle(GetPageDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.dynamicPageRepository.FindByCondition(x => x.SettingType == request.SettingType, false).Select(x => new DynamicPageDto()
            {
                Description = x.Description,
                Id = x.Id,
                SettingType = x.SettingType,
                SettingTypeDescription = x.SettingTypeDescription,
            }).FirstOrDefaultAsync();
            return new ResponseModel<DynamicPageDto>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
