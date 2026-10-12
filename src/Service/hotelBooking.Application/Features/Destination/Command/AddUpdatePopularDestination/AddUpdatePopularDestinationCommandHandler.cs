using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Destination.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Destination.Command.AddUpdatePopularDestination
{
    public class AddUpdatePopularDestinationCommandHandler : IRequestHandler<AddUpdatePopularDestinationCommand, ResponseModel<Guid>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        private string _message = MessageConstants.CreatedSuccess("Popular Destination");
        public AddUpdatePopularDestinationCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<Guid>> Handle(AddUpdatePopularDestinationCommand request, CancellationToken cancellationToken)
        {
            var destination = _mapper.Map<PopularDestiation>(request);
            if (destination.Id != new Guid())
                _message = MessageConstants.UpdatedSuccess("Popular Destination");
            var Id = await _repository.popularDestinationRepository.AddUpdate(destination);
            await _repository.SaveAsync();

            return new ResponseModel<Guid>()
            {
                Data = Id,
                Succeeded = true,
                Message = _message
            };
        }
    }
}
