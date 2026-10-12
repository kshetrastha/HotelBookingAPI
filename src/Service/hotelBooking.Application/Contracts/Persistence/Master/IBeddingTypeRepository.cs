using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Application.Features.Master.Queries.GetBeddingTypeList.Dto;
using hotelBooking.Application.Features.Master.Queries.GetBeddingTypeList;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using hotelBooking.Application.Features.Master.Queries.GetBeddingTypeDetail;
using hotelBooking.Application.Features.Master.Command.DeleteBeddingType;

namespace hotelBooking.Application.Contracts.Persistence.Master
{
    public interface IBeddingTypeRepository
    {
        void Create(BeddingType model);
        void Update(BeddingType model);
        Task<BeddingTypeDto> GetDetails(GetBeddingTypeDetailQuery query);
        Task<int> Delete(DeleteBeddingTypeCommand command);
        Task<BeddingTypePaginationDto> GetListAsync(GetBeddingTypeListQuery request);

    }
}
