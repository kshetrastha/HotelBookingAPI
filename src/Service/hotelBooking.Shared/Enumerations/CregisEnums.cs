using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Shared.Enumerations
{
    internal class CregisEnums
    {
    }
    public enum CregisStatus : byte
    {
        Pending = 1,
        Paid = 2,
        Expired = 3,
        Failed = 4,
        PaidPartial = 5,
        PaidOver = 6
    }
    public enum CregisLogType : byte
    {
        CreateRequest = 1,
        CreateResponse = 2,
        Callback = 3,
        Error = 4,
        WithdrawCallback = 5,
    }
    public enum CregisBookingSource
    {
        Hotel,
        TpHotel
    }
}
