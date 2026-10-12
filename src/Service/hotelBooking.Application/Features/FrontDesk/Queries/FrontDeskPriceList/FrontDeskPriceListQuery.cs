using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.FrontDesk;
using hotelBooking.Domain.Common.Client;
using hotelBooking.Domain.Entities.FrontDesk.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.FrontDesk.Queries.FrontDeskPriceList;
public class FrontDeskPriceListQuery : IRequest<ResponseModel<List<FrontDeskRateDto>>>
{
    public DateOnly CheckInDate { get; set; }
    public DateOnly CheckOutDate { get; set; }
    public Guid RatePlanId { get; set; }
    public Guid BeddingRoomTypeMatrixId { get; set; }
}

public class FrontDeskPriceListQueryHandler : IRequestHandler<FrontDeskPriceListQuery, ResponseModel<List<FrontDeskRateDto>>>
{
    private readonly IFrontDeskService _frontDeskService;
    public FrontDeskPriceListQueryHandler(IFrontDeskService frontDeskService)
    {
        _frontDeskService = frontDeskService;
    }
    public async Task<ResponseModel<List<FrontDeskRateDto>>> Handle(FrontDeskPriceListQuery request, CancellationToken cancellationToken)
    {
        var result = await _frontDeskService.GetPriceList(request);
        return new ResponseModel<List<FrontDeskRateDto>>()
        {
            Succeeded = true,
            Message = MessageConstants.Fetched,
            Data = result,
        };
    }
}
