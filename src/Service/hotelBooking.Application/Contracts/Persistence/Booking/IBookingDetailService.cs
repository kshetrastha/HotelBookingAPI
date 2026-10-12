using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Client.Queries.BookingList;
using hotelBooking.Application.Features.Client.Queries.BookingList.Models;
using hotelBooking.Application.Features.Client.Queries.LoyaltyTransaction;
using hotelBooking.Application.Features.Client.Queries.LoyaltyTransaction.Models;
using hotelBooking.Domain.Entities.Booking.DatabaseModel;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using hotelBooking.Shared.EmailModel.Booking;

namespace hotelBooking.Application.Contracts.Persistence.Booking
{
    public interface IBookingDetailService : IRepositoryBase<BookingDetail>
    {
        Task<ExendedBookingDetailDto> GetDetail(string Id);
        Task<BookingPaginationDto> GetList(BookingListQuery model);
        Task<LoyaltyTransactionPaginationDto> GetList(LoyaltyTransactionQuery model);
        Task<BookingEmailModel> PrepareEmailModel(string BookingNumber);
        Task<PackageBookingDetailDto> GetPackageDetail(string bookingNumber);
        Task<PackageBookingEmailModel> PreparePackageEmailModel(string BookingNumber);
        Task<TransferBookingDetailDto> GetTransferDetail(string bookingNumber);
        Task<TransferBookingEmailModel> PrepareTransferEmailModel(string BookingNumber);
        Task StartCancelAfterLimitJob(string bookingId);
    }
}
