using System.Text.Json.Serialization;

namespace HotelBooking_Client.Models.Common
{
    public class ResponseModel<T>
    {
        public ResponseModel() { }
        public ResponseModel(T response)
        {
            Succeeded = true;
            Message = string.Empty;
            Errors = null;
            Data = response;
        }
        public T Data { get; set; }
        public bool Succeeded { get; set; }
        public string[] Errors { get; set; }
        public string Message { get; set; }
        [JsonIgnore]
        public string IconType
        {
            get
            {
                return Succeeded ? "success" : "error";
            }
        }
    }
}
