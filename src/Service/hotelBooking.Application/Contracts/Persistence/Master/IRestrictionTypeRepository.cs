using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.Master.Command.DeleteRestrictionType;
using hotelBooking.Application.Features.Master.Queries.GetRestrictionTypeDetail;
using hotelBooking.Application.Features.Master.Queries.GetRestrictionTypeDropdown;
using hotelBooking.Application.Features.Master.Queries.GetRestrictionTypeList;
using hotelBooking.Application.Features.Master.Queries.GetRestrictionTypeList.Dto;
using hotelBooking.Application.Models.Authentication;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Contracts.Persistence.Master
{
    public interface IRestrictionTypeRepository
    {
        void Create(RestrictionType model);
        void Update(RestrictionType model);
        Task<int> Delete(DeleteRestrictionTypeCommand command);
        Task<RestrictionTypePaginationDto> GetListAsync(GetRestrictionTypeListQuery query);
        Task<RestrictionTypeDto> GetDetail(GetRestrictionTypeDetailQuery query);
        Task<List<ParentDropdownModel>> GetDropdown(GetRestrictionTypeDropdownQuery query);

    }
}
