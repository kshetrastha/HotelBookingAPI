using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetBoardBasisDetail
{
    public class GetBoardBasisDetailQueryHandler : IRequestHandler<GetBoardBasisDetailQuery, ResponseModel<BoardBasisDto>>
    {
        private readonly IRepositoryManager _repository;

        public GetBoardBasisDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<BoardBasisDto>> Handle(GetBoardBasisDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.boardBasisRepository.GetDetails(request);
            return new ResponseModel<BoardBasisDto>()
            {
                Data = data,
                Succeeded = true,
                Message = "Fetched Successfully."
            };
        }
    }
}
