using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdateBoardBasis
{
    public class UpdateBoardBasisCommandHandler : IRequestHandler<UpdateBoardBasisCommand, ResponseModel<string>>
    {
        private const string _message = "Board basis updated successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public UpdateBoardBasisCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(UpdateBoardBasisCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<BoardBasis>(request);
                _repository.boardBasisRepository.Update(data);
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
