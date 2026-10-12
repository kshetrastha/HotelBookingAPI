namespace HotelBooking_Client.Models.Hotel
{
    public class PopularLandmarkSearchModel
    {
        public int Type { get; set; }
        public string Name { get; set; }
        public double Distance { get; set; } //---> always in KM
    }
}
