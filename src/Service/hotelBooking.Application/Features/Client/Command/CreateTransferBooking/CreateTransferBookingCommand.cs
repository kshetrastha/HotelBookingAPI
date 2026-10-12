using AutoMapper;
using hotelBooking.Application.Common.AppSession;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.Common;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Booking.DatabaseModel;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Domain.Entities.Transfer.DatabaseModel;
using hotelBooking.Shared.Enumerations;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using MediatR;

namespace hotelBooking.Application.Features.Client.Command.CreateTransferBooking;
public class CreateTransferBookingCommand : TransferBookingModel, IRequest<ResponseModel<string>>
{
}

public class CreateTransferBookingCommandHandler : IRequestHandler<CreateTransferBookingCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;
    private TransferDetail transferDetail = new();
    private readonly IUtilitiesService _utilitiesService;
    private readonly ICurrentUser _currentUser;
    private decimal userLoyaltyAmount = 0;

    public CreateTransferBookingCommandHandler(IRepositoryManager repository, IMapper mapper,
        IUtilitiesService utilitiesService, ICurrentUser currentUser)
    {
        _repository = repository;
        _mapper = mapper;
        _utilitiesService = utilitiesService;
        _currentUser = currentUser;
    }

    public async Task<ResponseModel<string>> Handle(CreateTransferBookingCommand request, CancellationToken cancellationToken)
    {
        transferDetail = _repository.transferDetailRepository.FindById(request.TransferDetailId);
        if (transferDetail != null)
        {
            if (!ValidLoyaltyAmount(request))
                return new ResponseModel<string>(false, "Cannot use specified loyalty point.", string.Empty);

            var data = _mapper.Map<BookingDetail>(request);
            data.TransferRequest = new TransferRequest()
            {
                TransferDetailId = request.TransferDetailId,
                From = request.From,
                To = request.To,
                CheckInTime = request.CheckInTime,
                CheckInDate = request.CheckInDate,
                PerAdult = request.PerAdult,
                PerChild = request.PerChild,
                PriceTypeId = request.PriceTypeId,
                PricingType = request.PricingType,
                VehicleTypeId = request.VehicleTypeId,
                VehicleCount = request.VehicleCount,
            };
            data.ContactPerson.UserId = _currentUser.GetUserId();
            var BookingNumber = _utilitiesService.GenerateBookingNumber("TRF");
            while (_repository.bookingDetailRepository.FindByCondition(x => x.BookingNumber == BookingNumber, false).Any())
            {
                BookingNumber = _utilitiesService.GenerateBookingNumber("TRF");
            }
            data.Room = 0;
            data.BookingNumber = BookingNumber;
            data.ServiceId = request.TransferDetailId;
            data.PaymentStatus = PaymentStatusEnum.Pending;
            data.BookingStatus = BookingStatusEnum.Hold;
            data.Service = TransactionForEnum.Transfer;
            data.DiscountAmount = userLoyaltyAmount;
            data.TotalAmount = request.TotalAmount;
            data.PaidAmount = request.PaidAmount;

            _repository.bookingDetailRepository.Create(data);
            await _repository.SaveAsync();

            return new ResponseModel<string> { Succeeded = true, Message = "Transfer request has been placed successfully.", Data = data.BookingNumber };
        }
        return new ResponseModel<string>(false, "Transfer not found.", null);
    }

    private bool ValidLoyaltyAmount(CreateTransferBookingCommand model)
    {
        var userLoyaltyPoint = _currentUser.GetLoyaltyPoint();
        var totalPrice = model.TotalAmount;
        userLoyaltyAmount = GetLoyaltyAmount(model);
        if (model.UseLoyaltyPoint == LoyaltyDropdown.UsePoint)
        {
            if (userLoyaltyPoint < model.LoyaltyPoint)
                return false;
        }
        return totalPrice >= userLoyaltyAmount;
    }

    private decimal GetLoyaltyAmount(CreateTransferBookingCommand model)
    {
        var userLoyaltyPoint = _currentUser.GetLoyaltyPoint();
        decimal useLoyaltyAmount = 0;
        if (model.UseLoyaltyPoint == LoyaltyDropdown.UseAll)
            return useLoyaltyAmount = userLoyaltyPoint;
        else if (model.UseLoyaltyPoint == LoyaltyDropdown.UsePoint)
            return useLoyaltyAmount = model.LoyaltyPoint;
        return useLoyaltyAmount;
    }
}
