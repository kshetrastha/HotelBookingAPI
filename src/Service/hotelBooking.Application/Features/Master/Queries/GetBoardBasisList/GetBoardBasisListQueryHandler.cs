using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Master.Queries.GetBoardBasisList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetBoardBasisList
{
    public class GetBoardBasisListQueryHandler : IRequestHandler<GetBoardBasisListQuery, ResponseModel<BoardBasisPaginationDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetBoardBasisListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<BoardBasisPaginationDto>> Handle(GetBoardBasisListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.boardBasisRepository.GetListAsync(request);
                return new ResponseModel<BoardBasisPaginationDto>
                {
                    Succeeded = true,
                    Message = "Fetched successfully.",
                    Data = data
                };
            }catch(Exception)
            {
                throw;
            }
        }
    }
}
