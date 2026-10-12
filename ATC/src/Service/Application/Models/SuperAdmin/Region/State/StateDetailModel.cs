namespace Application.Models.SuperAdmin.Region.State
{
    public class StateDetailModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? StateCode { get; set; }
        public int CountryId { get; set; }
        public string Country { get; set; }
    }
}