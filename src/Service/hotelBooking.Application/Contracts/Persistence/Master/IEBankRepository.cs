using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.Master.Command.DeleteEBank;
using hotelBooking.Application.Features.Master.Queries.EBankDetail;
using hotelBooking.Application.Features.Master.Queries.EBankDropdown;
using hotelBooking.Application.Features.Master.Queries.EBankList;
using hotelBooking.Application.Features.Master.Queries.EBankList.Dto;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.Master
{
    public interface IEBankRepository : IRepositoryBase<EBankCode>
    {
        Task<int> Delete(DeleteEBankCommand command);
        Task<EBankCodeDto> GetDetails(EBankDetailQuery query);
        Task<EBankPaginationDto> GetListAsync(EBankListQuery model);
        Task<List<ParentDropdownModel>> GetDropdown(EBankDropdownQuery model);
    }
}
