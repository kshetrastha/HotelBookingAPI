namespace Application.Models.SuperAdmin.Region.City
{
    public class CityDetailModel
    {
        public int Id { get; set; }
        public string CityName { get; set; }
        public int StateId { get; set; }
        public string State { get; set; }
        public int CountryId { get; set; }
        public string Country { get; set; }
    }
}
