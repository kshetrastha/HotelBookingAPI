using HotelBooking_Client.Models.Hotel;

namespace HotelBooking_Client.Models.Tour
{
    public class TourListModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string? Content { get; set; }
        public List<Guid>? Images { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? FileUrl { get; set; }
        public string? OriginalName { get; set; }
        public bool IsActive { get; set; }
        public List<ImageSearchModel> ImageList { get; set; }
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
