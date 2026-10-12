using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelDetail
{
    public class GetDetailQueryHandler : IRequestHandler<GetDetailQuery, ResponseModel<DetailHotelModel>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        public GetDetailQueryHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<DetailHotelModel>> Handle(GetDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.hotelDetailsRepository.GetHotelDetailByIdAsync(request.Id);
            return new ResponseModel<DetailHotelModel> {
                Succeeded = true,
                Message = MessageConstants.Fetched,
                Data = data
            };
        }
    }
}
