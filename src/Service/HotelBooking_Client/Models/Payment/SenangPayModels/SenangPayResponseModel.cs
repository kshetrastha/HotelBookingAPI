namespace HotelBooking_Client.Models.Payment.SenangPayModels
{
    public class SenangPayResponseModel
    {
        public string status_id { get; set; }
        public string order_id { get; set; }
        public string msg { get; set; }
        public string transaction_id { get; set; }
        public string hash { get; set; }
        public string transaction_type { get; set; }
    }
}
