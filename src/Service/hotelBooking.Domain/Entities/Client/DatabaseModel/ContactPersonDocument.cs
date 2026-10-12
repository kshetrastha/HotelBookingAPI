using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Client.DatabaseModel;
[Table("ContactPersonDocument", Schema = "Client")]
public class ContactPersonDocument : EntityBase
{
    public int Type { get; set; }
    public string IdNo { get; set; }

    public Guid FrontDocumentFileId { get; set; }
    public Guid? BackDocumentFileId { get; set; }

    public Guid TargetId { get; set; }
    public int TargetType { get; set; }
}
