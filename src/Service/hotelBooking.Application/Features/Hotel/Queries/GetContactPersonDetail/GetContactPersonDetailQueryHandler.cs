using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetContactPersonDetail
{
    public class GetContactPersonDetailQueryHandler : IRequestHandler<GetContactPersonDetailQuery, ResponseModel<HotelContactPersonDetail>>
    {
        private readonly string _message = "Fetched Successfully.";
        private readonly IRepositoryManager _manager;
        public GetContactPersonDetailQueryHandler(IRepositoryManager manager)
        {
            _manager = manager;
        }
        public async Task<ResponseModel<HotelContactPersonDetail>> Handle(GetContactPersonDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _manager.hotelContactPersonRepository.GetHotelContactPersonByIdAsync(request);
            return new ResponseModel<HotelContactPersonDetail>
            {
                Data = data,
                Succeeded = true,
                Message = _message
            };
        }
    }
}
