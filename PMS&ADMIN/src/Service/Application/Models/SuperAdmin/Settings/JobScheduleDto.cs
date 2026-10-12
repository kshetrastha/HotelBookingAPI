using Application.Models.Common;

namespace Application.Models.SuperAdmin.Settings
{
    public class JobScheduleDto
    {
        public string JobName { get; set; }
        public string JobKey { get; set; }
        public string CronExpression { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateJobScheduleDto : JobScheduleDto
    {
    }

    public class UpdateJobScheduleDto : JobScheduleDto
    {
        public Guid Id { get; set; }
    }

    public class JobScheduleListModel : JobScheduleDto
    {
        public Guid Id { get; set; }
    }

    public class JobSchedulesViewModel
    {
        public List<JobScheduleListModel> DataList { get; set; }
    }
    public class TriggerJobCommand 
    {
        public string JobKey { get; set; }
    }
}
