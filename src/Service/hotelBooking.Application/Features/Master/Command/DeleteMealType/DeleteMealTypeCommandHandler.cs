using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Master.Command.DeleteMasterAmenities;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteMealType
{
    public class DeleteMealTypeCommandHandler : IRequestHandler<DeleteMealTypeCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        public DeleteMealTypeCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(DeleteMealTypeCommand request, CancellationToken cancellationToken)
        {
            bool status = false;
            if (await _repository.mealTypeRepository.Delete(request) > 0)
                status = true;
            return new ResponseModel<string>()
            {
                Succeeded = status,
                Message = status ? "Deleted Successfully." : "Internal server error."
            };
        }
    }
}
