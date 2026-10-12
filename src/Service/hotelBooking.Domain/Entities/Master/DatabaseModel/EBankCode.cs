using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Master.DatabaseModel
{
    [Table("EBankCode", Schema = "Master")]
    public class EBankCode : EntityBase
    {
        public string Bank { get; set; }
        public string Code { get; set; }
    }
}
