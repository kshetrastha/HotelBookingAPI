using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using MediatR;

namespace hotelBooking.Application.Features.Region.Command.AddUpdateCountry
{
    public class AddUpdateCountryCommandHandler : IRequestHandler<AddUpdateCountryCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public AddUpdateCountryCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(AddUpdateCountryCommand request, CancellationToken cancellationToken)
        {
            return await _repository.regionRepository.AddUpdateCountry(request);
        }
    }
}
