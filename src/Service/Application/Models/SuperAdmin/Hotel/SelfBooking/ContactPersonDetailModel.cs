using System.ComponentModel.DataAnnotations;

namespace Application.Models.SuperAdmin.Hotel.SelfBooking
{
    public class ContactPersonDetailModel
    {
        public Guid? UserId { get; set; }
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public string AddressLine1 { get; set; } = default!;
        public string? AddressLine2 { get; set; }
        public string State { get; set; } = default!;
        public string ZipCode { get; set; } = default!;
        public string? SpecialRequests { get; set; }
        public List<DocumentListModel> DocumentList { get; set; }
    }

    public class DocumentListModel
    {
        public int Type { get; set; }
        public string IdNo { get; set; }
        public IFormFile FrontFile { get; set; }
        public Guid? FrontDocumentFileId { get; set; }
        public IFormFile? BackFile { get; set; }
        public Guid? BackDocumentFileId { get; set; }
    }
}
