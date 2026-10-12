using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Package.Queries.PackageBookingDetail;
public class PackageBookingDetailQuery : IRequest<ResponseModel<PackageBookingDetailDto>>
{
    public string BookingNumber { get; set; }
}

public class PackageBookingDetailQueryHandler : IRequestHandler<PackageBookingDetailQuery, ResponseModel<PackageBookingDetailDto>>
{
    private readonly IRepositoryManager _repository;
    public PackageBookingDetailQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }
    public async Task<ResponseModel<PackageBookingDetailDto>> Handle(PackageBookingDetailQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.bookingDetailRepository.GetPackageDetail(request.BookingNumber);
        return new ResponseModel<PackageBookingDetailDto>()
        {
            Data = data,
            Succeeded = true,
            Message = MessageConstants.Fetched
        };
    }
}