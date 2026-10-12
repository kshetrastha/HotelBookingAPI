using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetRateAllotment;
public class RateAllotmentQuery : IRequest<ResponseModel<List<FrontDeskAllotmentModel>>>
{
    public Guid HotelDetailsId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}

public class RateAllotmentQueryHandler : IRequestHandler<RateAllotmentQuery, ResponseModel<List<FrontDeskAllotmentModel>>>
{
    private readonly IRepositoryManager _repository;
    public RateAllotmentQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }
    public async Task<ResponseModel<List<FrontDeskAllotmentModel>>> Handle(RateAllotmentQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.allotmentRepository.GetDetail(request);
        return new ResponseModel<List<FrontDeskAllotmentModel>>(true, MessageConstants.Fetched, data);
    }
}
