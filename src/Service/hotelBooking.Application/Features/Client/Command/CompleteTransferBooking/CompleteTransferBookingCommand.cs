using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.Email;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Booking.DatabaseModel;
using hotelBooking.Shared.PaymentModel.SenangPayModels;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace hotelBooking.Application.Features.Client.Command.CompleteTransferBooking;
public class CompleteTransferBookingCommand : SenangPayResponseModel, IRequest<ResponseModel<string>>
{
}

public class CompleteTransferBookingCommandHandler : IRequestHandler<CompleteTransferBookingCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMediator _mediator;
    private readonly IBookingEmailService _emailService;
    private BookingDetail? booking = new();
    public CompleteTransferBookingCommandHandler(IRepositoryManager repository, IMediator mediator, IBookingEmailService emailService)
    {
        _repository = repository;
        _mediator = mediator;
        _emailService = emailService;
    }

    public async Task<ResponseModel<string>> Handle(CompleteTransferBookingCommand request, CancellationToken cancellationToken)
    {
        booking = _repository.bookingDetailRepository.FindByCondition(x => x.BookingNumber == request.order_id, false)
            .Include(x => x.PackageList).Include(x => x.BookingDetailList).FirstOrDefault();
        if (booking is not null)
        {
            booking.PaymentResponse = JsonSerializer.Serialize(request);
            booking.Message = request.msg;
            if (request.status_id == 1)
            {
                booking.PaymentStatus = Shared.Enumerations.BookingEnumerations.PaymentStatusEnum.Paid;
                booking.BookingStatus = Shared.Enumerations.BookingEnumerations.BookingStatusEnum.Confirmed;
                booking.TransactionId = request.transaction_id;
                booking.TransactionFrom = request.transaction_type;
                booking.PaidAmount = booking.TotalAmount - booking.DiscountAmount;
                await HandleTransactionLog(request);
            }
            else
            {
                booking.PaymentStatus = Shared.Enumerations.BookingEnumerations.PaymentStatusEnum.Failed;
                booking.BookingStatus = Shared.Enumerations.BookingEnumerations.BookingStatusEnum.Hold;
            }
            await HandleUserTransaction();

            var det = new BookingDetailList();
            det.Amount = booking.PaidAmount;
            det.PaymentStatus = booking.PaymentStatus;
            det.PaymentRequest = booking.PaymentRequest;
            det.PaymentResponse = booking.PaymentResponse;
            det.Message = booking.Message;
            det.TransactionId = booking.TransactionId;
            det.TransactionFrom = booking.TransactionFrom;
            if (!booking.BookingDetailList.Any())
                booking.BookingDetailList.Add(det);

            _repository.bookingDetailRepository.Update(booking);
            await _repository.SaveAsync();
            await SendEmailToUser();
            return new ResponseModel<string>() { Data = null, Succeeded = true, Message = "Booking completed!" };
        }
        return new ResponseModel<string>(false, "Booking not found", string.Empty);
    }

    public async Task HandleTransactionLog(CompleteTransferBookingCommand request)
    {
        var logData = _repository.transactionLogRepository.FindByCondition(x => x.BookingId == booking.BookingNumber, true).FirstOrDefault();
        logData.TransactionId = booking.TransactionId;
        logData.Response = booking.PaymentResponse;
        logData.TransactionFrom = request.transaction_type;
        _repository.transactionLogRepository.Update(logData);
    }

    public async Task HandleUserTransaction()
    {
        var transaction = _repository.userTransactionRepository.FindByCondition(x => x.BookingNumber == booking.BookingNumber, true).FirstOrDefault();
        transaction.PaymentStatus = booking.PaymentStatus;
        _repository.userTransactionRepository.Update(transaction);
        if (booking.PaymentStatus == Shared.Enumerations.BookingEnumerations.PaymentStatusEnum.Paid)
        {
            var userDetail = await _repository.userDetailsRepository.GetUserDetailByIdAsync(Guid.Parse(transaction.AspNetUserId));
            userDetail.LoyaltyPoint += transaction.PointGained;
            _repository.userDetailsRepository.Update(userDetail);
        }
    }

    public async Task SendEmailToUser()
    {
        var emailModel = await _repository.bookingDetailRepository.PrepareTransferEmailModel(booking.BookingNumber);
        await _emailService.TransferBookingConfirmation(emailModel);
    }
}
