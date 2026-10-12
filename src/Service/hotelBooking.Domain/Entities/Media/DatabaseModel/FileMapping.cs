using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Media.DatabaseModel
{
    [Table("FileMapping", Schema = "Media")]
    public class FileMapping : EntityBase
    {
        public Guid FileDetailId { get; set; }
        public Guid FileCategoryId { get; set; }
        public Guid TargetId { get; set; }
    }
}
