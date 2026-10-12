namespace Application.Models.SuperAdmin.Master.EBank
{
    public class EBankDto
    {
        public Guid Id { get; set; }
        public string Bank { get; set; }
        public string Code { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public string ActiveClass
        {
            get
            {
                return IsActive ? "success" : "danger";
            }
        }
        public string ActiveText
        {
            get
            {
                return IsActive ? "Active" : "Inactive";
            }
        }
    }
}
