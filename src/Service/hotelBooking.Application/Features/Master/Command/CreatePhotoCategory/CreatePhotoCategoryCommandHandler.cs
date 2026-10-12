using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreatePhotoCategory
{
    public class CreatePhotoCategoryCommandHandler : IRequestHandler<CreatePhotoCategoryCommand, ResponseModel<string>>
    {
        private const string _message = "Photo category added successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public CreatePhotoCategoryCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(CreatePhotoCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<PhotoCategory>(request);
                _repository.photocategoryRepository.Create(data);
                await _repository.SaveAsync();
                return new ResponseModel<string>()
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
