using Application.Interface;
using Application.Interface.SuperAdmin.Hotel;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.HotelModel;
using Application.Models.SuperAdmin.Hotel.SelfBooking;
using System.Reflection;

namespace Application.Repository.SuperAdmin.Hotel.SelfBooking
{
    public class SelfBookingService : ISelfBookingService
    {
        private readonly IClientService _clientService;

        public SelfBookingService(IClientService clientService)
        {
            _clientService = clientService;
        }

        public async Task<ResponseModel<string>> CreateBooking(SelfBookingCheckoutModel model)
        {
            var data = await _clientService.PostAsync<ResponseModel<string>>($"Hotel/SelfBooking", model);
            await UploadDocuments(model.ContactPerson.DocumentList, data.Data);
            return data;
        }

        public async Task UploadDocuments(List<DocumentListModel> DocumentList, string bookingNumber)
        {
            foreach (var docs in DocumentList)
            {
                docs.FrontDocumentFileId = await _clientService.SingleUpload(new SingleFileUploadModel() { File = docs.FrontFile, FileLocation = $"Booking/{bookingNumber}" });
                if (docs.BackFile != null)
                    docs.BackDocumentFileId = await _clientService.SingleUpload(new SingleFileUploadModel() { File = docs.BackFile, FileLocation = $"Booking/{bookingNumber}" });
            }
            await _clientService.PostAsync<ResponseModel<string>>($"Hotel/AddDocuments", new { BookingNumber = bookingNumber, DocumentList = DocumentList });
        }

        public async Task<HotelDetailSearchModel> GetDetail(BasicHotelSearchModel model)
        {
            var data = (await _clientService.GetAsync<ResponseModel<HotelDetailSearchModel>>($"HotelSearch/Detail?HotelId={model.HotelId}&CheckInDate={model.CheckInDate}" +
                $"&CheckOutDate={model.CheckOutDate}&Room={model.Room}&Adult={model.Adult}&Child={model.Child}")).Data;
            data.CheckOutDate = model.CheckOutDate;
            data.CheckInDate = model.CheckInDate;
            data.HotelId = model.HotelId;
            data.Room = model.Room;
            data.Adult = model.Adult;
            data.Child = model.Child;
            return data;
        }
    }
}
