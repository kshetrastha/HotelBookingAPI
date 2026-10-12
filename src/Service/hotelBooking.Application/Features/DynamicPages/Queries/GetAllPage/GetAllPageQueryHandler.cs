using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.DynamicPages.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Application.Features.DynamicPages.Queries.GetAllPage
{
    public class GetAllPageQueryHandler : IRequestHandler<GetAllPageQuery, ResponseModel<List<DynamicPageDto>>>
    {
        private readonly IRepositoryManager _repository;

        public GetAllPageQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<List<DynamicPageDto>>> Handle(GetAllPageQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.dynamicPageRepository.FindAll(false).Select(x => new DynamicPageDto()
            {
                Description = x.Description,
                Id = x.Id,
                SettingType = x.SettingType,
                SettingTypeDescription = x.SettingTypeDescription,
            }).ToListAsync();
            return new ResponseModel<List<DynamicPageDto>>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
