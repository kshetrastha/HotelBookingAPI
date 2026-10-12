using hotelBooking.Application.Features.Master.Queries.GetCancellationPolicyDetail;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using hotelBooking.Application.Features.Master.Queries.GetCancellationPolicyList;
using hotelBooking.Application.Features.Master.Queries.GetCancellationPolicyList.Dto;
using hotelBooking.Application.Features.Master.Command.DeleteCancellationPolicy;
using hotelBooking.Application.Features.Master.Queries.GetAllCancellationPolicy;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;

namespace hotelBooking.Application.Contracts.Persistence.Master
{
    public interface ICancellationPolicyRepository
    {
        void Create(CancellationPolicy model);
        void Update(CancellationPolicy model);
        Task<int> Delete(DeleteCancellationPolicyCommand command);
        Task<CancellationPolicyDto> GetDetails(GetCancellationPolicyDetailQuery query);
        Task<CancellationPolicyPaginationDto> GetListAsync(GetCancellationPolicyListQuery model);
        Task<List<ParentDropdownModel>> GetAllAsync(GetAllCancellationPolicyQuery model);

    }
}
