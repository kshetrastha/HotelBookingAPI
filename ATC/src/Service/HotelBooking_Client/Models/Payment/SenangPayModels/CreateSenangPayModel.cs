namespace HotelBooking_Client.Models.Payment.SenangPayModels
{
    public class CreateSenangPayModel
    {
        public string detail { get; set; }
        public string amount { get; set; }
        public string order_id { get; set; }
        public string hash { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string split_settlement { get; set; }

    }
}
