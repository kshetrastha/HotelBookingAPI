using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.UpdateRestrictionList
{
    public class UpdateRestrictionListCommandHandler : IRequestHandler<UpdateRestrictionListCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public UpdateRestrictionListCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<string>> Handle(UpdateRestrictionListCommand request, CancellationToken cancellationToken)
        {
            await _repository.hotelRestrictionRepository.UpdateList(request);
            return new ResponseModel<string>() { Succeeded = true, Message = MessageConstants.UpdatedSuccess("Restriction") };
        }
    }
}
