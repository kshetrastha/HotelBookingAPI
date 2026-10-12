using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Settings.DatabaseModel
{
    [Table("JobSchedules", Schema = "Setting")]
    public class JobSchedules : EntityBase
    {
        public string JobName { get; set; }
        public string JobKey { get; set; }
        public string CronExpression { get; set; }
        public string? Description { get; set; }
    }
}
