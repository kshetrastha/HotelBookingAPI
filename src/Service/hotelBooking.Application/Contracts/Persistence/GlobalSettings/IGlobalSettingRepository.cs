using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.GlobalConfiguration.Command.CreateGlobalSetting;
using hotelBooking.Domain.Entities.GlobalSettings.DatabaseModel;
using hotelBooking.Domain.Entities.GlobalSettings.DataTransferObjects;
using hotelBooking.Shared.Enumerations.GlobalSettingEnumeration;

namespace hotelBooking.Application.Contracts.Persistence.GlobalSettings
{
    public interface IGlobalSettingRepository : IRepositoryBase<GlobalSetting>
    {
        GlobalSetting? Get(GlobalSettingEnum settingType);
        Task<ResponseModel<string>> Create(CreateGlobalSettingCommand command);
        Task<List<GlobalSettingDto>> GetAll();
    }
}
