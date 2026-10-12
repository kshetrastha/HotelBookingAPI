namespace HotelBooking_Client.Models.Common
{
    public class HotelFilterDropdownModel
    {
        public int Id { get; set; }
        public string Value { get; set; }
        public string ColumnName { get; set; }
        public bool IsAsc { get; set; }
    }
}
