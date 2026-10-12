namespace hotelBooking.Shared.PaymentModel.SenangPayModels
{
    public class PayoutResponseModel
    {
        public int Status { get; set; }
        public string msg { get; set; }
        public string? ref_number { get; set; }
        public string? order_id { get; set; }
        public int? total_count { get; set; }
        public double? total_amount { get; set; }
    }
    public class PayoutErrorResponseModel
    {
        public string error { get; set; }
    }
}
