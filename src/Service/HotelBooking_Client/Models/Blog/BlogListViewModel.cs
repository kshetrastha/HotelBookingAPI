namespace HotelBooking_Client.Models.Blog
{
    public class BlogListViewModel
    {
        public int TotalView { get; set; }
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Content { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? FileUrl { get; set; }
        public string? OriginalName { get; set; }
    }
}
