using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreateBoardBasis
{
    public class CreateBoardBasisCommandHandler : IRequestHandler<CreateBoardBasisCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public CreateBoardBasisCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(CreateBoardBasisCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<BoardBasis>(request);
                _repository.boardBasisRepository.Create(data);
                await _repository.SaveAsync();
                return new ResponseModel<string>()
                {
                    Message = MessageConstants.CreatedSuccess("Board Basis"),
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
