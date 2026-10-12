using Application.Models.Common;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.Hotel.ContactPerson
{
    public class ContactPersonPaginationModel : PaginationModel
    {
        public ContactPersonPaginationModel() => PaginationSetting = new PaginationModel();
        public PaginationModel PaginationSetting { get; set; }
        public string? Name { get; set; }
        public required Guid HotelId { get; set; }
        [JsonIgnore]
        public List<ContactPersonDto> ContactPersonList { get; set; }
    }
    public class ContactPersonDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
    }
}
