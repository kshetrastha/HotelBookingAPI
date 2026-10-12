using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRates.Queries.GetHotelCancellation.Model;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetCancellationListDetail
{
    public class GetCancellationListDetailQueryHandler : IRequestHandler<GetCancellationListDetailQuery, ResponseModel<List<HotelCancellationDetailModel>>>
    {
        private readonly IRepositoryManager _repository;

        public GetCancellationListDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<List<HotelCancellationDetailModel>>> Handle(GetCancellationListDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.hotelCancellationRepository.GetListDetail(request);
            return new ResponseModel<List<HotelCancellationDetailModel>>
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
