using DinkToPdf;
using hotelBooking.Application.Common.AppSession;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.PaymentIntegrations;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Payment.Command.CreateTransactionLog;
using hotelBooking.Application.Features.Users.Commands.UserTransationHandler;
using hotelBooking.Domain.Entities.Booking.DatabaseModel;
using hotelBooking.Shared.Enumerations;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using hotelBooking.Shared.PaymentModel.SenangPayModels;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace hotelBooking.Application.Features.Package.Queries.PackagePaymentURL;
public class PackagePaymentURLQuery : IRequest<ResponseModel<CreateSenangPayModel>>
{
    public string BookingNumber { get; set; }
}

public class PackagePaymentURLQueryHandler : IRequestHandler<PackagePaymentURLQuery, ResponseModel<CreateSenangPayModel>>
{
    private readonly IRepositoryManager _repository;
    private readonly ISenangPayService _senangPayService;
    private readonly IMediator _mediator;
    private readonly ICurrentUser _currentUser;
    private BookingDetail booking = new();

    public PackagePaymentURLQueryHandler(IRepositoryManager repository, ISenangPayService senangPayService, IMediator mediator, ICurrentUser currentUser)
    {
        _repository = repository;
        _senangPayService = senangPayService;
        _mediator = mediator;
        _currentUser = currentUser;
    }

    public async Task<ResponseModel<CreateSenangPayModel>> Handle(PackagePaymentURLQuery request, CancellationToken cancellationToken)
    {
        booking = _repository.bookingDetailRepository.FindByCondition(x => x.BookingNumber == request.BookingNumber, false)
            .Include(x => x.ContactPerson).Include(x => x.PackageList).FirstOrDefault();
        if (booking != null)
        {
            var totalAmount = booking.PackageList.Sum(x => x.TotalPrice);
            var paymentModel = new CreateSenangPayModel()
            {
                detail = $"Payment_for_Package_Booking.",
                amount = totalAmount.ToString(),
                email = booking.ContactPerson.Email,
                name = booking.ContactPerson.FullName,
                phone = booking.ContactPerson.PhoneNumber,
                order_id = booking.BookingNumber,
            };
            paymentModel.hash = await _senangPayService.GetHash(paymentModel);
            var senangPayModel = new ResponseModel<CreateSenangPayModel>()
            {
                Data = paymentModel,
                Succeeded = true,
            };
            senangPayModel.Message = await _senangPayService.GetPaymentURL(paymentModel);
            booking.PaymentRequest = JsonSerializer.Serialize(paymentModel);
            booking.PaidAmount = (booking.TotalAmount - booking.DiscountAmount);
            _repository.bookingDetailRepository.Update(booking);
            await _repository.SaveAsync();
            await HandleTransactionLog();
            await HandleUserTransaction();
            return senangPayModel;
        }
        return new ResponseModel<CreateSenangPayModel>(false, "Booking not found.", null);
    }

    public async Task HandleUserTransaction()
    {
        await _mediator.Send(new UserTransationCommand()
        {
            AspNetUserId = _currentUser.GetUserId().ToString(),
            BookingDetailId = booking.Id,
            BookingNumber = booking.BookingNumber,
            TotalAmount = booking.TotalAmount,
            PaidAmount = booking.PaidAmount,
            DiscountedAmount = booking.DiscountAmount,
            PaymentStatus = PaymentStatusEnum.Pending,
            TransactionFor = TransactionForEnum.Package,
            PointUsed = booking.DiscountAmount
        });
    }
    public async Task HandleTransactionLog()
    {
        await _mediator.Send(new CreateTransactionLogCommand()
        {
            TransactionType = booking.PaymentStatus == PaymentStatusEnum.Deposited ? TransactionType.Deposit : TransactionType.Payment,
            TransactionForType = TransactionForEnum.Package,
            Amount = booking.PaidAmount,
            AspNetUserId = _currentUser.GetUserId().ToString(),
            BookingId = booking.BookingNumber,
            PaymentGateway = PaymentGateway.SenangPay,
            Request = booking.PaymentRequest,
            Remarks = $"Booking for {booking.Adult} ADT and {booking.Child} CHLD",
        });
    }
}