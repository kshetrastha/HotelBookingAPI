using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdateBeddingType
{
    public class UpdateBeddingTypeCommandHandler : IRequestHandler<UpdateBeddingTypeCommand, ResponseModel<string>>
    {
        private readonly string _message = "Bedding type updated successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        public UpdateBeddingTypeCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(UpdateBeddingTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<BeddingType>(request);
                _repository.beddingTypeRepository.Update(data);
                await _repository.SaveAsync();
                return new ResponseModel<string>
                {
                    Message = _message,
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
