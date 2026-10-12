using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Application.Features.Master.Queries.GetBoardBasisList.Dto;
using hotelBooking.Application.Features.Master.Queries.GetBoardBasisList;
using hotelBooking.Application.Features.Master.Command.DeleteBoardBasis;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using hotelBooking.Application.Features.Master.Queries.GetBoardBasisDetail;

namespace hotelBooking.Application.Contracts.Persistence.Master
{
    public interface IBoardBasisRepository
    {
        void Create(BoardBasis model);
        void Update(BoardBasis model);
        Task<int> Delete(DeleteBoardBasisCommand command);
        Task<BoardBasisDto> GetDetails(GetBoardBasisDetailQuery query);
        Task<BoardBasisPaginationDto> GetListAsync(GetBoardBasisListQuery model);
    }
}
