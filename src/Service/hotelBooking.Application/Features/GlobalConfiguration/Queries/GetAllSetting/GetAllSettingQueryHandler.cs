using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.GlobalSettings.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.GlobalConfiguration.Queries.GetAllSetting
{
    public class GetAllSettingQueryHandler : IRequestHandler<GetAllSettingQuery, ResponseModel<List<GlobalSettingDto>>>
    {
        private readonly IRepositoryManager _repository;

        public GetAllSettingQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<List<GlobalSettingDto>>> Handle(GetAllSettingQuery request, CancellationToken cancellationToken)
        {
            var globalSettings = await _repository.globalSettingRepository.GetAll();
            return new ResponseModel<List<GlobalSettingDto>>()
            {
                Data = globalSettings,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
