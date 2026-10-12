using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdateMealType
{
    public class UpdateMealTypeCommandHandler : IRequestHandler<UpdateMealTypeCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public UpdateMealTypeCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(UpdateMealTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<MealType>(request);
                _repository.mealTypeRepository.Update(data);
                await _repository.SaveAsync();
                return new ResponseModel<string>()
                {
                    Message = MessageConstants.UpdatedSuccess("Meal type"),
                    Succeeded = true
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
