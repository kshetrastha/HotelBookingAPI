using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.DeleteHotelRestriction
{
    public class DeleteHotelRestrictionCommandHandler : IRequestHandler<DeleteHotelRestrictionCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public DeleteHotelRestrictionCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(DeleteHotelRestrictionCommand request, CancellationToken cancellationToken)
        {
            bool status = false;
            if (await _repository.hotelRestrictionRepository.Delete(request) > 0)
                status = true;
            return new ResponseModel<string>()
            {
                Succeeded = status,
                Message = status ? MessageConstants.Deleted : MessageConstants.Error
            };
        }
    }
}
