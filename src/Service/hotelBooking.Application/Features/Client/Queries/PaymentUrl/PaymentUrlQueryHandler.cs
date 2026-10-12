using hotelBooking.Application.Common.AppSession;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.PaymentIntegrations;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Client.Queries.BookingDetail;
using hotelBooking.Application.Features.Hotel.Command.HotelTransationHandler;
using hotelBooking.Application.Features.Payment.Command.CreateTransactionLog;
using hotelBooking.Application.Features.Users.Commands.UserTransationHandler;
using hotelBooking.Domain.Entities.Booking.DataTransferObjects;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Shared.Enumerations;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using hotelBooking.Shared.Enumerations.Extension;
using hotelBooking.Shared.Enumerations.GlobalSettingEnumeration;
using hotelBooking.Shared.PaymentModel.SenangPayModels;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace hotelBooking.Application.Features.Client.Queries.PaymentUrl
{
    public class PaymentUrlQueryHandler : IRequestHandler<PaymentUrlQuery, ResponseModel<CreateSenangPayModel>>
    {
        private readonly ISenangPayService _senangPayService;
        private readonly IMediator _mediator;
        private readonly IRepositoryManager _repository;
        private readonly ICurrentUser _currentUser;
        private ExendedBookingDetailDto model = new();
        private Domain.Entities.Booking.DatabaseModel.BookingDetail bookingDetail = new();
        private decimal hotelAmount = 0;
        private decimal comissionPercentage = 0;
        private bool IsPaidToHotel;
        public PaymentUrlQueryHandler(ISenangPayService senangPayService, IMediator mediator, IRepositoryManager repository, ICurrentUser currentUser)
        {
            _senangPayService = senangPayService;
            _mediator = mediator;
            _repository = repository;
            _currentUser = currentUser;
        }


        public async Task<ResponseModel<CreateSenangPayModel>> Handle(PaymentUrlQuery request, CancellationToken cancellationToken)
        {

            

            model = (await _mediator.Send(new BookingDetailQuery() { BookingId = request.BookingNumber })).Data;
            bookingDetail = await _repository.bookingDetailRepository.FindByCondition(x => x.BookingNumber == model.BookingNumber, true).FirstOrDefaultAsync();
            Guid hotelId = model.RoomList.Select( x => x.HotelId).First();
            //var totalInSGD = bookingDetail.TotalAmount - bookingDetail.DiscountAmount;
            //var SGDUSDRate = _repository.currencyRateRepository.FindByCondition(a => a.IsActive && !a.IsDeleted && a.Currency == "SGD", false).FirstOrDefault();
            //var totalInUSD = totalInSGD * SGDUSDRate?.Rate ?? 1;
            //var MYRUSDRate = _repository.currencyRateRepository.FindByCondition(a => a.IsActive && !a.IsDeleted && a.Currency == "MYR", false).FirstOrDefault();

            //var totalInMYR = totalInUSD / MYRUSDRate?.Rate ?? 1;
            //var totalAmount = (int)Math.Round((totalInUSD), MidpointRounding.AwayFromZero);


            var paymentModel = new CreateSenangPayModel()
            {
                detail = $"Payment_for_Hotel_Booking.",
                amount = (bookingDetail.TotalAmount - bookingDetail.DiscountAmount).ToString(),
                //amount = totalAmount.ToString(),
                email = model.ContactPerson.Email,
                name = model.ContactPerson.FullName,
                phone = model.ContactPerson.PhoneNumber,
                order_id = model.BookingNumber,
                split_settlement = SplitSettlement(hotelId)
            };
            paymentModel.hash = await _senangPayService.GetHash(paymentModel);
            var senangPayModel = new ResponseModel<CreateSenangPayModel>()
            {
                Data = paymentModel,
                Succeeded = true,
            };
            senangPayModel.Message = await _senangPayService.GetPaymentURL(paymentModel);
            await SaveRequest(JsonSerializer.Serialize(paymentModel));
            await HandleUserTransaction();
            await HandleHotelTransaction(hotelId);
            await HandleTransactionLog();
            return senangPayModel;
        }

        public string SplitSettlement(Guid hotelId)
        {
            var hotelConfiguration = _repository.hotelConfigurationRepository.FindByCondition(x => x.HotelDetailsId == hotelId, false).FirstOrDefault();
            var globalComission = _repository.globalSettingRepository.Get(GlobalSettingEnum.DefaultCommission);
            comissionPercentage = globalComission != null ? decimal.Parse(globalComission.Value)
                : decimal.Parse(GlobalSettingEnum.DefaultCommission.GetDisplayDescription());
            if (hotelConfiguration is not null && !string.IsNullOrWhiteSpace(hotelConfiguration.SenangPayMerchantId))
            {
                var hotelComission = _repository.hotelCommissionRepository.FindByCondition(x => x.HotelDetailsId == hotelId, false).FirstOrDefault();
                string mwyAmount = string.Empty;
                if (hotelComission is not null)
                {
                    comissionPercentage = hotelComission.CommissionPercentage;
                    hotelAmount = model.TotalAmount * comissionPercentage;
                }
                else
                    hotelAmount = model.TotalAmount * comissionPercentage;
                //IsPaidToHotel = true;
                //var amt = (hotelAmount * 100).ToString("00");
                //return $"{hotelConfiguration.SenangPayMerchantId}:{amt}";
            }
            hotelAmount = model.TotalAmount * comissionPercentage;
            return string.Empty;
        }

        public async Task SaveRequest(string request)
        {
            bookingDetail.PaymentRequest = request;
            bookingDetail.PaidAmount = (bookingDetail.TotalAmount - bookingDetail.DiscountAmount);
            _repository.bookingDetailRepository.Update(bookingDetail);
            await _repository.SaveAsync();
        }

        public async Task HandleUserTransaction()
        {
            await _mediator.Send(new UserTransationCommand()
            {
                AspNetUserId = _currentUser.GetUserId().ToString(),
                BookingDetailId = bookingDetail.Id,
                BookingNumber = bookingDetail.BookingNumber,
                TotalAmount = bookingDetail.TotalAmount,
                PaidAmount = bookingDetail.PaidAmount,
                DiscountedAmount = bookingDetail.DiscountAmount,
                PaymentStatus = PaymentStatusEnum.Pending,
                TransactionFor = TransactionForEnum.HotelBooking,
                PointUsed = bookingDetail.DiscountAmount
            });
        }

        public async Task HandleTransactionLog()
        {
            await _mediator.Send(new CreateTransactionLogCommand()
            {
                TransactionType = bookingDetail.PaymentStatus == PaymentStatusEnum.Deposited ? TransactionType.Deposit : TransactionType.Payment,
                TransactionForType = TransactionForEnum.HotelBooking,
                Amount = bookingDetail.PaidAmount,
                AspNetUserId = _currentUser.GetUserId().ToString(),
                BookingId = bookingDetail.BookingNumber,
                PaymentGateway = PaymentGateway.SenangPay,
                Request = bookingDetail.PaymentRequest,
                Remarks = $"Booking for {bookingDetail.Adult} ADT and {bookingDetail.Child} CHLD",
            });
        }

        public async Task HandleHotelTransaction(Guid hotelId)
        {
            await _mediator.Send(new HotelTransactionCommand()
            {
                BookingDetailId = bookingDetail.Id,
                BookingNumber = bookingDetail.BookingNumber,
                TotalAmount = bookingDetail.TotalAmount,
                ComissionPercentage = comissionPercentage,
                PaymentStatus = PaymentStatusEnum.Pending,
                HotelDetailsId = hotelId,
                HotelAmount = hotelAmount,
                Commission = (1 - comissionPercentage) * bookingDetail.TotalAmount,
                CommissionStatus = PaymentStatusEnum.Pending,
                IsWalkIn = false
            });
        }

    }
}