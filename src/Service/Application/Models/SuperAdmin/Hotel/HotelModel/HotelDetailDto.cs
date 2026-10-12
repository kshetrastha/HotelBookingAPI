namespace Application.Models.SuperAdmin.Hotel.HotelModel
{
    public class HotelDetailDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public int EstablishedYear { get; set; }
        public bool IsActive { get; set; }
        public Guid? HotelChainId { get; set; }
        public Guid? HotelSubChainId { get; set; }
        public string? HotelChainName { get; set; }
        public string? HotelSubChainName { get; set; }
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
                return IsActive ? "Published" : "UnPubllished";
            }
        }
        public string ButtonText
        {
            get
            {
                return IsActive ? "UnPubllish" : "Publish";
            }
        }
    }
}
