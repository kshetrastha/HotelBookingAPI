using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreateBeddingType
{
    public class CreateBeddingTypeCommandHandler : IRequestHandler<CreateBeddingTypeCommand, ResponseModel<string>>
    {
        private readonly string _message = "Bedding type added successfully.";
        private readonly IRepositoryManager _manager;
        private readonly IMapper _mapper;
        public CreateBeddingTypeCommandHandler(IRepositoryManager manager, IMapper mapper)
        {
            _manager = manager;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(CreateBeddingTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<BeddingType>(request);
                _manager.beddingTypeRepository.Create(data);
                await _manager.SaveAsync();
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
