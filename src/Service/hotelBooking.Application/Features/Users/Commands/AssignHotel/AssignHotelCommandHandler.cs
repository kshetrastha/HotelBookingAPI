using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Users.Commands.AssignHotel
{
    public class AssignHotelCommandHandler : IRequestHandler<AssignHotelCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public AssignHotelCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(AssignHotelCommand request, CancellationToken cancellationToken)
        {
            if (await _repository.userHotelRepository.AssignHotel(request))
                return new ResponseModel<string>() { Succeeded = true, Message = MessageConstants.UpdatedSuccess("Hotel assignment") };
            else
                return new ResponseModel<string>() { Succeeded = true, Message = MessageConstants.Error };
        }
    }
}
