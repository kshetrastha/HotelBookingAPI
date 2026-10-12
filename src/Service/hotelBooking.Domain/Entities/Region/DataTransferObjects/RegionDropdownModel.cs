namespace hotelBooking.Domain.Entities.Region.DataTransferObjects
{
    public class RegionDropdownModel
    {
        public int Id { get; set; }

        /// <summary>
        /// Name of country or city for dropdown
        /// </summary>
        public string Text { get; set; }
        public string Alpha2Code { get; set; }
    }
}
