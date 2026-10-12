using hotelBooking.Application.Common.AppSession;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.Email;
using hotelBooking.Application.Contracts.Infrastructure.TravelPrologue;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Client.Command.HotelPayment;
using hotelBooking.Application.Features.Client.Queries.BookingDetail;
using hotelBooking.Domain.Entities.Booking.DatabaseModel;
using hotelBooking.Domain.Entities.TravelPrologue;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace hotelBooking.Application.Features.Client.Command.CompleteBooking;

public class CompleteBookingCommandHandler : IRequestHandler<CompleteBookingCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMediator _mediator;
    private readonly ICurrentUser _currentUser;
    private readonly IBookingEmailService _emailService;
    private readonly ITravelPrologueService _travelPrologueService;

    private BookingDetail? data = new();
    public CompleteBookingCommandHandler(IRepositoryManager repository, IMediator mediator, ICurrentUser currentUser, IBookingEmailService emailService, ITravelPrologueService travelPrologueService)
    {
        _repository = repository;
        _mediator = mediator;
        _currentUser = currentUser;
        _emailService = emailService;
        _travelPrologueService = travelPrologueService;
    }

    public async Task<ResponseModel<string>> Handle(CompleteBookingCommand request, CancellationToken cancellationToken)
    {
        string message = "Booking completed!";
        bool isSucceded = true;

        if(request.order_id.StartsWith("TP-"))
        {
            var orderId = request.order_id;

            var firstDashIndex = orderId.IndexOf('-');
            if (firstDashIndex <= 0 || firstDashIndex == orderId.Length - 1)
            {
                throw new Exception("Invalid order id format.");
            }

            var prefix = orderId.Substring(0, firstDashIndex); // TP
            var idPart = orderId.Substring(firstDashIndex + 1);
            if (!Guid.TryParse(idPart, out var entityId))
            {
                throw new Exception("Invalid entity id in order id.");
            }

            var bookins = _repository.bookingOrderRepository.FindById(entityId);
            if(bookins !=null)
            {
                bookins.PaymentResponse = JsonSerializer.Serialize(request);
                if (request.status_id == 1)
                {
                    bookins.PaymentStatus = (int)Shared.Enumerations.BookingEnumerations.PaymentStatusEnum.Paid;
                    bookins.TransactionId = request.transaction_id;
                    bookins.TransactionFrom = request.transaction_type;
                    //await HandleAllotment();
                    //await HandleTransactionLog(request);

                    //await HandleUserTransaction();
                    //handle payout request for hotel

                    await _travelPrologueService.BookRoom(bookins.Id);
                }
                else
                {
                    isSucceded = false;
                    bookins.PaymentStatus = (int)Shared.Enumerations.BookingEnumerations.PaymentStatusEnum.Failed;
                    message = request.msg.Replace('_', ' ');
                }
         
                


                _repository.bookingOrderRepository.Update(bookins);
                await _repository.SaveAsync();
                //await SendEmailToUser();
                return new ResponseModel<string>() { Data = null, Succeeded = true, Message = "Booking completed!" };

            }
            return new ResponseModel<string>(false, "Booking not found", string.Empty);

        }
        else
        {
            data = _repository.bookingDetailRepository.FindByCondition(x => x.BookingNumber == request.order_id, true)
               .Include(x => x.BookingDetailList).FirstOrDefault();
            if (data is not null)
            {
                data.PaymentResponse = JsonSerializer.Serialize(request);
                data.Message = request.msg;
                if (request.status_id == 1)
                {
                    data.PaymentStatus = Shared.Enumerations.BookingEnumerations.PaymentStatusEnum.Paid;
                    data.BookingStatus = Shared.Enumerations.BookingEnumerations.BookingStatusEnum.Confirmed;
                    data.TransactionId = request.transaction_id;
                    data.TransactionFrom = request.transaction_type;
                    await HandleAllotment();
                    await HandleTransactionLog(request);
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

    public async Task HandleTransactionLog(CompleteBookingCommand request)
    {
        var logData = _repository.transactionLogRepository.FindByCondition(x => x.BookingId == data.BookingNumber, true).FirstOrDefault();
        logData.TransactionId = data.TransactionId;
        logData.Response = data.PaymentResponse;
        logData.TransactionFrom = request.transaction_type;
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

