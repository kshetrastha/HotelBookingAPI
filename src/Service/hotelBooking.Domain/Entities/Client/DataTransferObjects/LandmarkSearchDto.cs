namespace hotelBooking.Domain.Entities.Client.DataTransferObjects
{
    public class LandmarkSearchDto
    {
        public int Type { get; set; }
        public string Name { get; set; }
        public double Distance { get; set; } //---> always in KM
    }
}
