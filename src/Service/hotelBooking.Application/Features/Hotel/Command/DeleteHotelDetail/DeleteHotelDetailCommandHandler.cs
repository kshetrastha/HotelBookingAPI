using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.DeleteHotelDetail
{
    public class DeleteHotelDetailCommandHandler : IRequestHandler<DeleteHotelDetailCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public DeleteHotelDetailCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(DeleteHotelDetailCommand request, CancellationToken cancellationToken)
        {
            bool status = false;
            if (await _repository.hotelDetailsRepository.Delete(request) > 0)
                status = true;
            return new ResponseModel<string>()
            {
                Succeeded = status,
                Message = status ? MessageConstants.Deleted : MessageConstants.Error
            };
        }
    }
}
