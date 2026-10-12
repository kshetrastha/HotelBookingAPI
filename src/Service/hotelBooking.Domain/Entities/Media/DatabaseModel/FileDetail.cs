using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Media.DatabaseModel
{
    [Table("FileDetail", Schema = "Media")]
    public class FileDetail : EntityBase
    {
        public required string FileURL { get; set; }
        public required string OriginalName { get; set; }
        public required string ContentType { get; set; }
        public required string FileName { get; set; }
    }
}
