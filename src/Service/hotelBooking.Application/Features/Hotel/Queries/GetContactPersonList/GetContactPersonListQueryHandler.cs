using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetContactPersonList.Dto;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetContactPersonList
{
    public class GetContactPersonListQueryHandler : IRequestHandler<GetContactPersonListQuery, ResponseModel<HotelContactPersonPaginationDto>>
    {
        private readonly string _message = "Fetched Successfully.";
        private readonly IRepositoryManager _repository;
        public GetContactPersonListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<HotelContactPersonPaginationDto>> Handle(GetContactPersonListQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.hotelContactPersonRepository.GetListAsync(request);
            return new ResponseModel<HotelContactPersonPaginationDto>
            {
                Data = data,
                Succeeded = true,
                Message = _message
            };
        }
    }
}
