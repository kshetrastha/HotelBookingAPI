using Microsoft.AspNetCore.Http;

namespace hotelBooking.Domain.Entities.Client.DataTransferObjects;
public class SelfBookingContactPersonDetailDto : ContactPersonDetailDto
{
    //public List<DocumentListModel> DocumentList { get; set; }
}

public class DocumentListModel
{
    public int Type { get; set; }
    public string IdNo { get; set; }
    public Guid FrontDocumentFileId { get; set; }
    public Guid? BackDocumentFileId { get; set; }
}