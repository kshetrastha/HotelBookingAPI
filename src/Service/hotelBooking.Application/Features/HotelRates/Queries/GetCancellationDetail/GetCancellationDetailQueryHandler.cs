using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRates.Queries.GetHotelCancellation.Model;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetCancellationDetail
{
    public class GetCancellationDetailQueryHandler : IRequestHandler<GetCancellationDetailQuery, ResponseModel<HotelCancellationDetailModel>>
    {
        private readonly IRepositoryManager _repository;

        public GetCancellationDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<HotelCancellationDetailModel>> Handle(GetCancellationDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.hotelCancellationRepository.GetDetail(request);
            return new ResponseModel<HotelCancellationDetailModel>
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}

