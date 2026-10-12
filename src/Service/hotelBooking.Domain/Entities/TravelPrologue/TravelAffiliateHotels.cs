using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.TravelPrologue
{
    [Table("TravelAffiliateHotels", Schema = "Prologue")]

    public class TravelAffiliateHotels : EntityBase
    {
        public string HotelName { get; set; }
        public string TpHotelId { get; set; }
        public string CountryName { get; set; }
        public int CountryId { get; set; }
        public string CityName { get; set; }
        public int CityId { get; set; }
        public int? TPCityId { get; set; }


    }
}
