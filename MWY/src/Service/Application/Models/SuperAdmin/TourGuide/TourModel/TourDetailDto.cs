namespace Application.Models.SuperAdmin.TourGuide.TourModel
{
    public class TourDetailDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Image { get; set; } = null!;
        public bool IsActive { get; set; }
        public string ActiveText
        {
            get
            {
                return IsActive ? "Active" : "Inactive";
            }
        }
        public string ActiveClass
        {
            get
            {
                return IsActive ? "success" : "danger";
            }
        }
    }
}
