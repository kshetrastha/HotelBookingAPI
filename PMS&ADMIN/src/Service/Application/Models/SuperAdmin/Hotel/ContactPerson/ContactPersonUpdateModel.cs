namespace Application.Models.SuperAdmin.Hotel.ContactPerson
{
    public class ContactPersonUpdateModel : ContactPersonCreateModel
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; }
    }
}
