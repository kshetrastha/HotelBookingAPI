using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.TravelPrologue;
using hotelBooking.Shared.TravelPrologueModel;
using MediatR;
using System.Text.Json;

namespace hotelBooking.Application.Features.TravelPrologue.Queries.GetHotelDetailByHotelId
{
    public class GetHotelDetailByHotelIdQueryHandler : IRequestHandler<GetHotelDetailByHotelIdQuery, ResponseModel<TravelPrologueHotelDetailData>>
    {
        private readonly ITravelPrologueService _travelPrologueService;

        public GetHotelDetailByHotelIdQueryHandler(ITravelPrologueService travelPrologueService)
        {
            _travelPrologueService = travelPrologueService;
        }

        public async Task<ResponseModel<TravelPrologueHotelDetailData>> Handle(GetHotelDetailByHotelIdQuery request, CancellationToken cancellationToken)
        {
            var result = await _travelPrologueService.GetHotelDetailByHotelIdAsync(               
                request.HotelId,
                request.CheckInDate.ToString("yyyy-MM-dd"),
                request.CheckOutDate.ToString("yyyy-MM-dd"),
                request.PAX.Sum(a=>a.Adult),
                request.PAX.Sum(a=>a.Child),
                request.PAX.Count,                
                request.PassportIssuanceCountry,
                request.PAX);
            

            if(result.LstRooms.Count ==0)
            {
                return new ResponseModel<TravelPrologueHotelDetailData>
                {
                    Succeeded = false,
                    Message = "No rooms found"
                };
            }
            return new ResponseModel<TravelPrologueHotelDetailData>
            {
                Succeeded = true,
                Data = result,
                Message = "Fetched successfully"
            };
        }
    }
}
