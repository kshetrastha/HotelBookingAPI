using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRates.Queries.GetHotelCancellation.Model;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetHotelCancellation
{
    public class GetHotelCancellationQueryHandler : IRequestHandler<GetHotelCancellationQuery, ResponseModel<List<HotelCancellationDetailModel>>>
    {
        private readonly IRepositoryManager _repository;

        public GetHotelCancellationQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<List<HotelCancellationDetailModel>>> Handle(GetHotelCancellationQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.hotelCancellationRepository.GetList(request);
            return new ResponseModel<List<HotelCancellationDetailModel>>(){
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
