using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Shared.ConfigurationModels
{
    public class CregisSetting
    {
        public string DepositProjectID { get; set; }
        public string GatewayUrl { get; set; }
        public string DepositAPIKey { get; set; }
        public string DepositCallBack { get; set; }
        public int DepositValidTime { get; set; }
        public long WithdrawProjectId { get; set; }
        public string WithdrawAPIKey { get; set; }
        public string WithdrawCallBack { get; set; }
        public string GVCTokenPID { get; set; }
        public string GVCTokenAPIKey { get; set; }
        public string GVCTokenCallBack { get; set; }
    }
}
