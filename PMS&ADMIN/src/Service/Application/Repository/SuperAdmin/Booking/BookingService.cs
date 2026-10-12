using Application.Interface;
using Application.Interface.SuperAdmin.Booking;
using Application.Models.Common;
using Application.Models.SuperAdmin.Booking.UserBooking;

namespace Application.Repository.SuperAdmin.Booking
{
    public class BookingService : IBookingService
    {
        private readonly IClientService _client;

        public BookingService(IClientService client)
        {
            _client = client;
        }

        public async Task<UserBookingPaginationModel> GetList(UserBookingPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<UserBookingPaginationModel>>("ClientBooking/GetList", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }

        public async Task<BookingDetailModel> BookingDetail(string Id)
        {
            var data = await _client.GetAsync<ResponseModel<BookingDetailModel>>($"HotelSearch/BookingDetail?BookingId={Id}");
            return data.Data;
        }
        public async Task<BookingDetailModel> BookingDetailForTp(string Id)
        {
            var data = await _client.GetAsync<ResponseModel<BookingDetailModel>>($"HotelSearch/BookingDetailForTp?BookingId=TP-{Id}");
            return data.Data;
        }
        public async Task<LoyaltyPaginationModel> GetList(LoyaltyPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<LoyaltyPaginationModel>>("ClientBooking/LoyaltyLog", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }

        public async Task<PackageBookingDetailDto> PackageBookingDetail(string Id)
        {
            var data = await _client.GetAsync<ResponseModel<PackageBookingDetailDto>>($"PackageSearch/BookingDetail?BookingNumber={Id}");
            return data.Data;
        }
    }
}
