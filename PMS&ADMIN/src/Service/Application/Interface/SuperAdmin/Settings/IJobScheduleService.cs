using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Settings;

namespace Application.Interface.SuperAdmin.Settings
{
    public interface IJobScheduleService : ITransientService
    {
        Task<JobSchedulesViewModel> GetAll();
        Task<ResponseModel<string>> Create(JobScheduleDto model);
        Task<ResponseModel<string>> Update(UpdateJobScheduleDto model);
        Task<JobScheduleListModel> GetById(Guid Id);
        Task<ResponseModel<string>> Delete(Guid Id);
        Task<ResponseModel<string>> Trigger(string Id);
    }
}
