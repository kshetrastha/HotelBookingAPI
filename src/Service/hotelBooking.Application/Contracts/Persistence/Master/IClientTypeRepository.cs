using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using hotelBooking.Application.Features.Master.Queries.GetClientTypeList;
using hotelBooking.Application.Features.Master.Queries.GetClientTypeList.Dto;
using hotelBooking.Application.Features.Master.Command.DeleteClientType;
using hotelBooking.Application.Features.Master.Queries.GetClientTypeDetail;

namespace hotelBooking.Application.Contracts.Persistence.Master
{
    public interface IClientTypeRepository
    {
        void Create(ClientType model);
        void Update(ClientType model);
        Task<int> Delete(DeleteClientTypeCommand command);
        Task<ClientTypeDto> GetDetails(GetClientTypeDetailQuery query);
        Task<ClientTypePaginationDto> GetListAsync(GetClientTypeListQuery model);
    }
}
