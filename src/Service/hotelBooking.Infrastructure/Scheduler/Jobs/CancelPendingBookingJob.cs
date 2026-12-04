using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.Enumerations;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using Microsoft.Extensions.Logging;
using Quartz;

namespace hotelBooking.Infrastructure.Scheduler.Jobs
{
    public class CancelPendingBookingJob : IJob
    {
        private readonly ILogger<CancelPendingBookingJob> _logger;
        private readonly IRepositoryManager _repositoryManager;
        public CancelPendingBookingJob(ILogger<CancelPendingBookingJob> logger, IRepositoryManager repositoryManager)
        {
            _logger = logger;
            _repositoryManager = repositoryManager;
        }
        public async Task Execute(IJobExecutionContext context)
        {
            var bookingId = context.JobDetail.JobDataMap.GetString("bookingId");
            var bookingSource = context.JobDetail.JobDataMap.GetString("bookingSource");
            Guid.TryParse(bookingId, out var BookingOrderId);

            if (string.IsNullOrEmpty(bookingId))
            {
                _logger.LogWarning("CancelPendingBookingJob fired without a bookingId.");
                return;
            }
            if (bookingSource == CregisBookingSource.TpHotel.ToString())
            {
                var order = _repositoryManager.bookingOrderRepository.FindById(BookingOrderId);
                // only orders still on hold whose payment never arrived; paid / deposited / confirmed orders are left alone
                if (order != null
                    && order.BookingStatus == (int)TravelAffiliateBookingStatus.Hold
                    && order.PaymentStatus != (int)PaymentStatusEnum.Paid
                    && order.PaymentStatus != (int)PaymentStatusEnum.Deposited)
                {
                    order.PaymentStatus = (int)PaymentStatusEnum.Failed;
                    order.BookingStatus = (int)TravelAffiliateBookingStatus.Canceled;
                    order.PaymentResponse = "booking Canceled as payment was not received till threshold limit";
                    await _repositoryManager.bookingOrderRepository.UpdateAsync(order);
                }
            }
            else
            {
                var data = _repositoryManager.bookingDetailRepository.FindByCondition(x => x.BookingNumber == bookingId, true)
                          .FirstOrDefault();
                if (data != null
                    && data.BookingStatus == BookingStatusEnum.Hold
                    && data.PaymentStatus != PaymentStatusEnum.Paid
                    && data.PaymentStatus != PaymentStatusEnum.Deposited)
                {
                    data.PaymentStatus = Shared.Enumerations.BookingEnumerations.PaymentStatusEnum.Failed;
                    data.BookingStatus = Shared.Enumerations.BookingEnumerations.BookingStatusEnum.Canceled;
                    data.Message = "booking Canceled as payment was not received till threshold limit";
                    await _repositoryManager.bookingDetailRepository.UpdateAsync(data);

                }

            }


            _logger.LogInformation("Checking pending booking {BookingId} for auto-cancellation.", bookingId);

        }
    }
}
