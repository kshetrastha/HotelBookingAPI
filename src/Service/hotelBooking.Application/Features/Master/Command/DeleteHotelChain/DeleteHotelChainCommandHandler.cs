using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteHotelChain
{
    public class DeleteHotelChainCommandHandler : IRequestHandler<DeleteHotelChainCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public DeleteHotelChainCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(DeleteHotelChainCommand request, CancellationToken cancellationToken)
        {
            bool status = false;
            if (await _repository.hotelChainRepository.Delete(request) > 0)
                status = true;
            return new ResponseModel<string>()
            {
                Succeeded = status,
                Message = status ? "Deleted Successfully." : "Internal server error."
            };
        }
    }
}
