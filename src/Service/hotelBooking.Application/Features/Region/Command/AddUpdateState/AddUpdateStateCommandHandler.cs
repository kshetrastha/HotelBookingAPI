using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using MediatR;

namespace hotelBooking.Application.Features.Region.Command.AddUpdateState
{
    public class AddUpdateStateCommandHandler : IRequestHandler<AddUpdateStateCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public AddUpdateStateCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(AddUpdateStateCommand request, CancellationToken cancellationToken)
        {
            return await _repository.regionRepository.AddUpdateState(request);
        }
    }
}
