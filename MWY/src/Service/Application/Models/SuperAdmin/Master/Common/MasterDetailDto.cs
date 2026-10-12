namespace Application.Models.SuperAdmin.Master.Common
{
    public class MasterDetailDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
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
