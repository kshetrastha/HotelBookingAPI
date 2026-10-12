using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.GlobalSettings;
using hotelBooking.Application.Features.GlobalConfiguration.Command.CreateGlobalSetting;
using hotelBooking.Domain.Entities.GlobalSettings.DatabaseModel;
using hotelBooking.Domain.Entities.GlobalSettings.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Repositories.Base;
using hotelBooking.Shared.Enumerations.Extension;
using hotelBooking.Shared.Enumerations.GlobalSettingEnumeration;
using hotelBooking.Shared.ResponseMessage;
using Microsoft.Extensions.Configuration;

namespace hotelBooking.Infrastructure.Repositories.GlobalSettings
{
    public class GlobalSettingRepository : RepositoryBase<GlobalSetting>, IGlobalSettingRepository
    {
        private readonly RepositoryContext _repositoryContext;
        public GlobalSettingRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
            _repositoryContext = repositoryContext;
        }

        public async Task<ResponseModel<string>> Create(CreateGlobalSettingCommand command)
        {
            var data = Get(command.SettingType);
            if (data is null)
            {
                Create(new GlobalSetting()
                {
                    SettingType = command.SettingType,
                    Value = command.Value
                });
            }
            else
            {
                data.Value = command.Value;
                Update(data);
            }
            await _repositoryContext.SaveChangesAsync();
            return new ResponseModel<string>(MessageConstants.CreatedSuccess(command.SettingType.GetDescription()));
        }

        public GlobalSetting? Get(GlobalSettingEnum settingType)
        {
            return FindByCondition(x => x.SettingType == settingType, false).FirstOrDefault() ?? null;
        }

        public async Task<List<GlobalSettingDto>> GetAll()
        {
            var globalEnumList = Enum.GetValues<GlobalSettingEnum>().ToList();
            var dataList = (from en in globalEnumList
                            join dbValues in FindAll(true)
                            on en equals dbValues.SettingType into settingList
                            from set in settingList.DefaultIfEmpty()
                            select new GlobalSettingDto()
                            {
                                Id = set?.Id ?? new Guid(),
                                SettingType = en,
                                Value = set?.Value ?? string.Empty
                            }).ToList();
            return dataList;
        }
    }
}
