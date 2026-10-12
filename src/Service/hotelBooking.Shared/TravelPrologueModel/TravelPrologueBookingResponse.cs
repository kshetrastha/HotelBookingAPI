using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Shared.TravelPrologueModel
{

    public class CreditBalance
    {
        public string Type { get; set; }
        public decimal BalanceAmount { get; set; }
        public string Currency { get; set; }
    }

    public class UpdatePurchasedProductDetailsRequest { }

    public class BookingResponse
    {
        public UpdatePurchasedProductDetailsRequest UpdatePurchasedProductDetailsRequest { get; set; }
        public string UniqueTxnId { get; set; }
        public string Amount { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string BookingStatus { get; set; }
        public bool IsPendingProviderConfirmation { get; set; }
        public string BookingId { get; set; }
        public string Currency { get; set; }
        public string ErrorMsg { get; set; }
        public string ProductType { get; set; }
        public string BookingRef { get; set; }
        public string CustomerBookingRef { get; set; }
        public string AgentBookingRef { get; set; }
        public string MainagentBookingRef { get; set; }
        public string ProductBookingId { get; set; }
        public object ObjActivitySearch { get; set; }
        public bool Status { get; set; }
        public bool IsPayLink { get; set; }
        public string PaymentId { get; set; }
        public string PaymentType { get; set; }
        public string CardNumber { get; set; }
        public string ExpiryDate { get; set; }
        public string CreditCardUrl { get; set; }
        public string TransactionID { get; set; }
        public string SourceApplication { get; set; }
        public string PNRNumber { get; set; }
        public bool IsPromotion { get; set; }
        public int AgentID { get; set; }
        public string paymenttypemsg { get; set; }
        public List<CreditBalance> CreditBalances { get; set; }
        public int TransPK { get; set; }
        public string Provider { get; set; }
        public string CancellationPolicy { get; set; }
        public string ImportantInformation { get; set; }
        public string AdditionalInformation { get; set; }
        public string SupplierConfirmationRemarks { get; set; }
    }


}
