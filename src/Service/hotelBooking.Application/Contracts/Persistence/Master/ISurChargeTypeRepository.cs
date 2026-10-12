using hotelBooking.Application.Features.Master.Command.DeleteSurChargeType;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using hotelBooking.Application.Features.Master.Queries.GetSurChargeTypeList.Dto;
using hotelBooking.Application.Features.Master.Queries.GetSurChargeTypeList;
using hotelBooking.Application.Features.Master.Queries.GetSurChargeTypeDetail;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.Master.Queries.GetAllCancellationPolicy;
using hotelBooking.Application.Features.Master.Queries.GetSurChargeTypeDropdown;

namespace hotelBooking.Application.Contracts.Persistence.Master
{
    public interface ISurChargeTypeRepository
    {
        void Create(SurChargeType model);
        void Update(SurChargeType model);
        Task<SurChargeTypePaginationDto> GetListAsync(GetSurChargeTypeListQuery model);
        Task<SurChargeTypeDto> GetDetail(GetSurChargeTypeDetailQuery model);
        Task<int> Delete(DeleteSurChargeTypeCommand model);
        Task<List<ParentDropdownModel>> GetDropdown(GetSurchargeTypeDropdownQuery model);


    }
}
