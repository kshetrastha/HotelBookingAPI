using hotelBooking.Application.Common.AppSession;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.Email;
using hotelBooking.Application.Contracts.Infrastructure.TravelPrologue;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Client.Command.CompleteBooking;
using hotelBooking.Application.Features.Client.Command.HotelPayment;
using hotelBooking.Application.Features.Client.Queries.BookingDetail;
using hotelBooking.Domain.Entities.Booking.DatabaseModel;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Client.Command.CompleteBookingWithCregis
{
    public class CompleteBookingWithCregisCommand : IRequest<ResponseModel<string>>
    {
        public string OrderId { get; set;  }
        public bool PaymentSuccessfull { get; set; }
        public string msg { get; set; } 
        public string transaction_id { get; set;  }
    }

    public class CompleteBookingWithCregisCommandHandler : IRequestHandler<CompleteBookingWithCregisCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMediator _mediator;
        private readonly ICurrentUser _currentUser;
        private readonly IBookingEmailService _emailService;
        private readonly ITravelPrologueService _travelPrologueService;

        private BookingDetail? data = new();

        public CompleteBookingWithCregisCommandHandler(IRepositoryManager repository, IMediator mediator, ICurrentUser currentUser, IBookingEmailService emailService, ITravelPrologueService travelPrologueService)
        {
            _repository = repository;
            _mediator = mediator;
            _currentUser = currentUser;
            _emailService = emailService;
            _travelPrologueService = travelPrologueService;
        }

        public async Task<ResponseModel<string>> Handle(CompleteBookingWithCregisCommand request, CancellationToken cancellationToken)
        {
            string message = "Booking completed!";
            bool isSucceded = true;
            data = _repository.bookingDetailRepository.FindByCondition(x => x.BookingNumber == request.OrderId, true)
                          .Include(x => x.BookingDetailList).FirstOrDefault();
            if (data is not null)
            {
                data.PaymentResponse = JsonSerializer.Serialize(request);
                data.Message = request.msg;
                if (request.PaymentSuccessfull)
                {
                    data.PaymentStatus = Shared.Enumerations.BookingEnumerations.PaymentStatusEnum.Paid;
                    data.BookingStatus = Shared.Enumerations.BookingEnumerations.BookingStatusEnum.Confirmed;
                    data.TransactionId = request.transaction_id;
                    data.TransactionFrom = "Cregis";
                    await HandleAllotment();
                    await HandleTransactionLog();
                }
                else
                {
                    isSucceded = false;
                    data.PaymentStatus = Shared.Enumerations.BookingEnumerations.PaymentStatusEnum.Failed;
                    data.BookingStatus = Shared.Enumerations.BookingEnumerations.BookingStatusEnum.Hold;
                    message = request.msg.Replace('_', ' ');
                }

                var det = new BookingDetailList();
                det.Amount = data.PaidAmount;
                det.PaymentStatus = data.PaymentStatus;
                det.PaymentRequest = data.PaymentRequest;
                det.PaymentResponse = data.PaymentResponse;
                det.Message = data.Message;
                det.TransactionId = data.TransactionId;
                det.TransactionFrom = data.TransactionFrom;
                if (!data.BookingDetailList.Any())
                    data.BookingDetailList.Add(det);

                await HandleUserTransaction();

                //handle payout request for hotel
                await _mediator.Send(new HotelPaymentCommand() { BookingDetailId = data.Id });

                _repository.bookingDetailRepository.Update(data);
                await _repository.SaveAsync();
                await SendEmailToUser();
                return new ResponseModel<string>() { Data = null, Succeeded = true, Message = "Booking completed!" };
            }
            return new ResponseModel<string>(false, "Booking not found", string.Empty);

        }


        public async Task HandleAllotment()
        {
            var model = (await _mediator.Send(new BookingDetailQuery() { BookingId = data.BookingNumber })).Data;
            foreach (var item in model.RoomList)
            {
                var allotments = _repository.allotmentRepository.FindByCondition(x => x.RatePlanId == item.RatePlanId
                && x.BeddingRoomTypeMatrixId == item.BeddingRoomTypeMatrixId && x.Date >= model.CheckInDate && x.Date < model.CheckOutDate,
                true).ToList();
                allotments.ForEach(x => x.BookedRoom = x.BookedRoom + model.Room);
                await _repository.allotmentRepository.UpdateRangeAsync(allotments);
            }
        }

        public async Task HandleTransactionLog()
        {
            var logData = _repository.transactionLogRepository.FindByCondition(x => x.BookingId == data.BookingNumber, true).FirstOrDefault();
            logData.TransactionId = data.TransactionId;
            logData.Response = data.PaymentResponse;
            logData.TransactionFrom = "Cregis";
            _repository.transactionLogRepository.Update(logData);
        }

        public async Task HandleUserTransaction()
        {
            var transaction = _repository.userTransactionRepository.FindByCondition(x => x.BookingNumber == data.BookingNumber, true).FirstOrDefault();
            transaction.PaymentStatus = data.PaymentStatus;
            _repository.userTransactionRepository.Update(transaction);
            if (data.PaymentStatus == Shared.Enumerations.BookingEnumerations.PaymentStatusEnum.Paid)
            {
                var userDetail = await _repository.userDetailsRepository.GetUserDetailByIdAsync(Guid.Parse(transaction.AspNetUserId));
                userDetail.LoyaltyPoint += transaction.PointGained;
                _repository.userDetailsRepository.Update(userDetail);
            }
        }

        public async Task HandleHotelTransaction()
        {
            var transaction = _repository.hotelTranscationRepository.FindByCondition(x => x.BookingDetailId == data.Id, true).FirstOrDefault();
            transaction.PaymentStatus = data.PaymentStatus == Shared.Enumerations.BookingEnumerations.PaymentStatusEnum.Failed ? data.PaymentStatus : transaction.PaymentStatus;
            transaction.CommissionStatus = data.PaymentStatus;
            _repository.hotelTranscationRepository.Update(transaction);
        }

        public async Task SendEmailToUser()
        {
            var emailModel = await _repository.bookingDetailRepository.PrepareEmailModel(data.BookingNumber);
            await _emailService.BookingConfirmation(emailModel);
        }
    }
}
