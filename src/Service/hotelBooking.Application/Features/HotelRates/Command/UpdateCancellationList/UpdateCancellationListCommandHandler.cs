using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.UpdateCancellationList
{
    public class UpdateCancellationListCommandHandler : IRequestHandler<UpdateCancellationListCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public UpdateCancellationListCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<string>> Handle(UpdateCancellationListCommand request, CancellationToken cancellationToken)
        {
            await _repository.hotelCancellationRepository.UpdateList(request);
            return new ResponseModel<string>() { Succeeded = true, Message = MessageConstants.UpdatedSuccess("Cancellation policy") };
        }
    }
}
