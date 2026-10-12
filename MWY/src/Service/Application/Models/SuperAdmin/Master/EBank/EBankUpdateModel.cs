namespace Application.Models.SuperAdmin.Master.EBank
{
    public class EBankUpdateModel
    {
        public Guid Id { get; set; }
        public string Bank { get; set; }
        public string Code { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
