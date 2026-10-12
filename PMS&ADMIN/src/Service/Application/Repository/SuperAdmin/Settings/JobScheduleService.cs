using Application.Interface;
using Application.Interface.SuperAdmin.Settings;
using Application.Models.Common;
using Application.Models.SuperAdmin.Settings;

namespace Application.Repository.SuperAdmin.Settings
{
    public class JobScheduleService : IJobScheduleService
    {
        private readonly IClientService _client;

        public JobScheduleService(IClientService client)
        {
            _client = client;
        }

        public async Task<JobSchedulesViewModel> GetAll()
        {
            var data = await _client.GetAsync<ResponseModel<List<JobScheduleListModel>>>("JobSchedule/GetAll");
            return new JobSchedulesViewModel { DataList = data.Data };
        }

        public async Task<ResponseModel<string>> Create(JobScheduleDto model)
        {
            return await _client.PostAsync<ResponseModel<string>>("JobSchedule/Create", model);
        }

        public async Task<ResponseModel<string>> Update(UpdateJobScheduleDto model)
        {
            return await _client.PostAsync<ResponseModel<string>>("JobSchedule/Create", model);
        }

        public async Task<JobScheduleListModel> GetById(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<JobScheduleListModel>>($"JobSchedule/GetById?id={Id}");
            return data.Data;
        }

        public async Task<ResponseModel<string>> Delete(Guid Id)
        {
            return await _client.PostAsync<ResponseModel<string>>("JobSchedule/Delete", new { Id });
        }

        public async Task<ResponseModel<string>> Trigger(string Id)
        {
            return await _client.PostAsync<ResponseModel<string>>("JobSchedule/TriggerJob", new TriggerJobCommand { JobKey = Id });
        }
    }
}
