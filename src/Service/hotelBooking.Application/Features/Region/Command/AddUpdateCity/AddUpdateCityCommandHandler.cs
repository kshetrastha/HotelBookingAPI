using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using MediatR;

namespace hotelBooking.Application.Features.Region.Command.AddUpdateCity
{
    public class AddUpdateCityCommandHandler : IRequestHandler<AddUpdateCityCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public AddUpdateCityCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(AddUpdateCityCommand request, CancellationToken cancellationToken)
        {
            return await _repository.regionRepository.AddUpdateCity(request);
        }
    }
}
