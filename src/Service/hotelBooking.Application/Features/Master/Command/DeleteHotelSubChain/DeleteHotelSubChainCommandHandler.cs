using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteHotelSubChain
{
    public class DeleteHotelSubChainCommandHandler : IRequestHandler<DeleteHotelSubChainCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        public DeleteHotelSubChainCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(DeleteHotelSubChainCommand request, CancellationToken cancellationToken)
        {
            bool status = false;
            if (await _repository.hotelSubChainRepository.Delete(request) > 0)
                status = true;
            return new ResponseModel<string>()
            {
                Succeeded = status,
                Message = status ? "Deleted Successfully." : "Internal server error."
            };
        }
    }
}
