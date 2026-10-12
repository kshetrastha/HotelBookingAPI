using AutoMapper;
using hotelBooking.Application.Common.AppSession;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.Common;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Booking.DatabaseModel;
using hotelBooking.Domain.Entities.Package.DatabaseModel;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;
using hotelBooking.Shared.Enumerations;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using MediatR;

namespace hotelBooking.Application.Features.Package.Command.BookStaticPackage;
public class BookStaticPackageCommand : PackageBookingModel, IRequest<ResponseModel<string>>
{

}

public class BookStaticPackageCommandHandler : IRequestHandler<BookStaticPackageCommand, ResponseModel<string>>
{
    private readonly IMapper _mapper;
    private readonly IRepositoryManager _repository;
    private StaticDetail packageDetail = new();
    private readonly IUtilitiesService _utilitiesService;
    private readonly ICurrentUser _currentUser;

    public BookStaticPackageCommandHandler(IMapper mapper, IRepositoryManager repository, IUtilitiesService utilitiesService, ICurrentUser currentUser)
    {
        _mapper = mapper;
        _repository = repository;
        _utilitiesService = utilitiesService;
        _currentUser = currentUser;
    }

    public async Task<ResponseModel<string>> Handle(BookStaticPackageCommand request, CancellationToken cancellationToken)
    {
        packageDetail = _repository.staticPackage.FindById(request.StaticDetailId);
        if (packageDetail != null)
        {
            var data = _mapper.Map<BookingDetail>(request);
            data.PackageList = request.RoomsSelected.Select(x => new RequestRoomPrice()
            {
                RoomType = x.RoomType,
                RoomWithPrice = x.RoomWithPrice,
                TotalPrice = x.TotalPrice
            }).ToList();
            data.ContactPerson.UserId = _currentUser.GetUserId();
            var BookingNumber = _utilitiesService.GenerateBookingNumber("PKG");
            while (_repository.bookingDetailRepository.FindByCondition(x => x.BookingNumber == BookingNumber, false).Any())
            {
                BookingNumber = _utilitiesService.GenerateBookingNumber("PKG");
            }
            data.Room = request.RoomsSelected.Count;
            data.BookingNumber = BookingNumber;
            data.ServiceId = request.StaticDetailId;
            data.PaymentStatus = PaymentStatusEnum.Pending;
            data.BookingStatus = BookingStatusEnum.Hold;
            data.Service = TransactionForEnum.Package;

            _repository.bookingDetailRepository.Create(data);
            await _repository.SaveAsync();

            return new ResponseModel<string> { Succeeded = true, Message = "Package request has been placed successfully.", Data = data.BookingNumber };
        }
        return new ResponseModel<string>(false, "Package not found.", null);
    }
}